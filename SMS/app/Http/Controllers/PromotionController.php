<?php

namespace App\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Models\Promotion;
use Illuminate\Http\Request;
use App\Traits\SchoolSession;
use App\Interfaces\UserInterface;
use App\Interfaces\SectionInterface;
use App\Interfaces\SchoolClassInterface;
use App\Repositories\PromotionRepository;
use App\Interfaces\SchoolSessionInterface;
use Illuminate\Support\Facades\Storage;
use Intervention\Image\ImageManager;
use Intervention\Image\Drivers\Gd\Driver;
use App\Helper\NumberHelper;
use App\Models\StudentCertificate;
use Intervention\Image\Format;
use Illuminate\Support\Facades\Auth;
use App\Models\User;
use Illuminate\Support\Facades\Log;

class PromotionController extends Controller
{
    use SchoolSession;

    protected $schoolSessionRepository;
    protected $userRepository;
    protected $schoolClassRepository;
    protected $schoolSectionRepository;
    protected $promotionRepository;

    /**
     * Create a new Controller instance
     * 
     * @param SchoolSessionInterface $schoolSessionRepository
     * @return void
     */
    public function __construct(
        SchoolSessionInterface $schoolSessionRepository,
        UserInterface $userRepository,
        SchoolClassInterface $schoolClassRepository,
        SectionInterface $schoolSectionRepository,
        PromotionRepository $promotionRepository
    ) {
        $this->schoolSessionRepository = $schoolSessionRepository;
        $this->userRepository = $userRepository;
        $this->schoolClassRepository = $schoolClassRepository;
        $this->schoolSectionRepository = $schoolSectionRepository;
        $this->promotionRepository = $promotionRepository;
    }
    /**
     * Display a listing of the resource.
     * @param  \Illuminate\Http\Request  $request
     * 
     * @return \Illuminate\Http\Response
     */
    public function index(Request $request)
    {
        $class_id = $request->query('class_id', 0);

        $promotionRepository = new PromotionRepository();
        $previousSession = $this->schoolSessionRepository->getPreviousSession();

        if (count($previousSession) < 1) {
            return back()->withError('No previous session');
        }

        $previousSessionClasses = $promotionRepository->getClasses($previousSession['id']);

        $previousSessionSections = $promotionRepository->getSections($previousSession['id'], $class_id);

        $current_school_session_id = $this->getSchoolCurrentSession();
        $currentSessionSections = $promotionRepository->getSectionsBySession($current_school_session_id);

        $currentSessionSectionsCounts = $currentSessionSections->count();
        $currentSessionSectionsCounts = -1;

        $data = [
            'previousSessionClasses'        => $previousSessionClasses,
            'class_id'                      => $class_id,
            'previousSessionSections'       => $previousSessionSections,
            'currentSessionSectionsCounts'  => $currentSessionSectionsCounts,
            'previousSessionId'             => $previousSession['id'],
        ];
        return view('promotions.index', $data);
    }

    /**
     * Show the form for creating a new resource.
     * @param  \Illuminate\Http\Request  $request
     * 
     * @return \Illuminate\Http\Response
     */
    public function create(Request $request)
    {
        $mode = $request->mode;
        $class_id = $request->query('previous_class_id');
        $section_id = $request->query('previous_section_id');
        $session_id = $request->query('previousSessionId');
        // dd($class_id, $section_id, $session_id);

        try {

            if ($class_id == null || $section_id == null || $session_id == null) {
                return abort(404);
            }

            $students = $this->userRepository->getAllStudents($session_id, $class_id, $section_id, $stayHostel = null, $takeFerry = null, $search = null);
            $schoolClass = $this->schoolClassRepository->findById($class_id);
            $section = $this->schoolSectionRepository->findById($section_id);

            $latest_school_session = $this->schoolSessionRepository->getLatestSession();

            $school_classes = $this->schoolClassRepository->getAllBySession($latest_school_session->id);

            $this->deleteAllPreviewCertificates();

            $data = [
                'students'      => $students,
                'schoolClass'   => $schoolClass,
                'section'       => $section,
                'school_classes' => $school_classes,
                'mode'          => $mode,
            ];

            return view('promotions.promote', $data);
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
    }

    /**
     * Store a newly created resource in storage.
     *
     * @param  \Illuminate\Http\Request  $request
     * @return \Illuminate\Http\Response
     */
    public function store(Request $request)
    {
        $id_card_numbers = $request->id_card_number;
        $student_ids = $request->student_id;
        // dd($request->student_id);
        // dd($id_card_numbers);
        $latest_school_session = $this->schoolSessionRepository->getLatestSession();

        $rows = [];
        $i = 0;
        foreach ($id_card_numbers as $i => $id_card_number) {
            $row = [
                'student_id'    => $student_ids[$i],
                'id_card_number' => $id_card_number,
                'class_id'      => $request->class_id[$i],
                'section_id'    => $request->section_id[$i],
                'session_id'    => $latest_school_session->id,
            ];
            array_push($rows, $row);
            $i++;
        }

        try {
            $promotionRepository = new PromotionRepository();
            $promotionRepository->massPromotion($rows);

            return back()->with('status', 'Promoting students was successful!');
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
    }

    /**
     * Display the specified resource.
     *
     * @param  \App\Models\Promotion  $promotion
     * @return \Illuminate\Http\Response
     */
    public function show(Promotion $promotion)
    {
        //
    }

    /**
     * Show the form for editing the specified resource.
     *
     * @param  \App\Models\Promotion  $promotion
     * @return \Illuminate\Http\Response
     */
    public function edit(Promotion $promotion)
    {
        //
    }

    /**
     * Update the specified resource in storage.
     *
     * @param  \Illuminate\Http\Request  $request
     * @param  \App\Models\Promotion  $promotion
     * @return \Illuminate\Http\Response
     */
    public function update(Request $request, Promotion $promotion)
    {
        //
    }

    /**
     * Remove the specified resource from storage.
     *
     * @param  \App\Models\Promotion  $promotion
     * @return \Illuminate\Http\Response
     */
    public function destroy(Promotion $promotion)
    {
        //
    }

    public function previewCertificates($studentId)
    {
        $user = Auth::user();
        $previousSession = $this->schoolSessionRepository->getPreviousSession();
        $session_year = $previousSession ? $previousSession['session_name'] : '';

        // Get the student
        $student = User::with('promotion')->find($studentId);

        if (!$student) {
            return redirect()->back()->with('error', __('localizationkeys.StudentNotFound'));
        }

        $promotion = $student->promotion;

        // Delete old preview certificate if exists
        $existingCertificate = StudentCertificate::where('student_id', $student->id)
            ->where('session_id', $student->promotion->session_id)
            ->first();

        if ($existingCertificate) {
            if ($existingCertificate->file_path && Storage::disk('public')->exists($existingCertificate->file_path)) {
                Storage::disk('public')->delete($existingCertificate->file_path);
            }
            $existingCertificate->delete();
        }

        // Generate preview certificate
        $data = $this->generateCertificate($student, $session_year, true);

        return view('promotions.preview_certificates', compact('data', 'student'));
    }

    public function generateCertificates(Request $request)
    {
        $previousSession = $this->schoolSessionRepository->getPreviousSession();
        $session_year = $previousSession ? $previousSession['session_name'] : '';
        $studentIds = $request->input('student_ids', []);
        $filePaths = [];
        foreach ($studentIds as $id) {
            $student = User::with('promotion', 'parent_info', 'township')->find($id);
            if (!$student) continue;
            $promotion = $student->promotion;
            // Delete old certificate
            $existingCertificate = StudentCertificate::where('student_id', $student->id)
                ->where('session_id', $student->promotion->session_id)
                ->first();
            if ($existingCertificate) {
                if ($existingCertificate->file_path && Storage::disk('public')->exists($existingCertificate->file_path)) {
                    Storage::disk('public')->delete($existingCertificate->file_path);
                }
                $existingCertificate->delete();
            }
            // Generate new certificate
            $data = $this->generateCertificate($student, $session_year, false);

            Log::info('Certificate Debug', [
                'student' => $student,
                'promotion' => $promotion,
                'data' => $data,
            ]);

            $this->promotionRepository->createStudentCertificate($student, $promotion, $data);
            $filePaths[] = $data['file_path'];
        }

        return response()->json([
            'success' => true,
            'message' => __('localizationkeys.GeneratedCertificatesSuccessfully'),
            'files'   => $filePaths
        ]);
    }

    public function generateCertificate($student, $session_year, $isPreview = false)
    {
        $manager = ImageManager::usingDriver(Driver::class);
        $img = $manager->decodePath(storage_path('app\public\template_certificate\template.png'));
        $fontPath = public_path('fonts/mmrtextb.ttf');
        $year = NumberHelper::ConvertNoEngToMm($session_year);
        $birthday = NumberHelper::ConvertNoEngToMm($student->birthday->format('d-m-Y'));
        $printedDate = NumberHelper::ConvertNoEngToMm(now()->format('d-m-Y'));
        $certificateNo = 'CERT-' . now()->format('Ymd') . '-' . $student->id;
        $birthdayWords = NumberHelper::convertMmDateToWords(NumberHelper::formatByLocale($student->birthday->format('d-m-Y')));
        $birthdayDay = NumberHelper::convertMmDayToWords(NumberHelper::formatByLocale($student->birthday->format('d-m-Y')));
        //Set Number value X/Y position and style
        $img->text($certificateNo, 210, 52, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        $img->text($certificateNo, 640, 52, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        // Set Father Name value X/Y position and style
        $img->text($student->parent_info->father_name, 100, 246, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        $img->text($student->parent_info->father_name, 600, 243, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        // Set Student Name value X/Y position and style
        $img->text($student->first_name, 350, 246, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        $img->text($student->first_name, 900, 243, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        // Set Year value X/Y position and style
        $img->text($year, 250, 276, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        $img->text($year, 1170, 243, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        // Set Township Name value X/Y position and style
        $img->text($student->township->township_name, 80, 310, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        $img->text($student->township->township_name,  640, 290, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });
        $img->text($student->promotion->schoolClass->class_name, 150, 370, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        // Set Student Name value X/Y position and style
        $img->text($student->first_name, 120, 530, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        // Set Registration Number value X/Y position and style
        // We need to fix registration number dynamically 
        $img->text('(၀၈၈)', 300, 498, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        $img->text('၀၈၈)', 710, 480, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        $img->text($student->first_name, 860, 480, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        // Set Date of Birth value X/Y position and style
        $img->text($birthday, 738, 525, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        $img->text($birthdayWords, 1100, 528, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        $img->text($birthdayDay, 540, 575, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        $img->text($birthday, 383, 560, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        $img->text($birthdayWords, 320, 590, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        $img->text($birthdayDay, 115, 623, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        $img->text($printedDate, 150, 655, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        $img->text($printedDate, 585, 620, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        if ($isPreview) {
            $filePath = 'students/certificates/preview_certificate/' . $student->id . '_preview.png';
            Storage::disk('public')->put($filePath, $img->encodeUsingFormat(Format::PNG, quality: 65));
            return [
                'file_path' => $filePath,
                'certificate_no' => $certificateNo,
            ];
        }
        $filePath = 'students/certificates/' . $session_year . '/' . $student->id . '_certificate.png';
        $absolutefilePath = 'students\\certificates\\' . $session_year . '\\' . $student->id . '_certificate.png';
        Storage::disk('public')->put($filePath, $img->encodeUsingFormat(Format::PNG, quality: 65));

        return [
            'file_path' => $filePath,
            'file_path_absolute' => $absolutefilePath,
            'certificate_no' => $certificateNo,
        ];
    }

    public function deleteAllPreviewCertificates()
    {
        try {
            $absolueFilePath = 'students\\certificates\\preview_certificate\\';
            $files = Storage::disk('public')->allFiles($absolueFilePath);
            Storage::disk('public')->delete($files);
        } catch (\Exception $e) {
            return false;
        }
        return true;
    }
}
