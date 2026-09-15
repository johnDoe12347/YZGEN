<?php

namespace App\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\Request;
use App\Traits\SchoolSession;
use App\Repositories\PromotionRepository;
use App\Interfaces\SchoolSessionInterface;
use App\Models\Promotion;
use App\Models\Students;
use Illuminate\Support\Facades\Storage;
use App\Models\StudentCertificate;
use Intervention\Image\ImageManager;
use Intervention\Image\Drivers\Gd\Driver;
use Illuminate\Support\Facades\Auth;
use Intervention\Image\Format;
use App\Helpers\NumberHelper;
use App\Traits\SchoolSession as TraitsSchoolSession;

class PromotionController extends Controller
{
    use SchoolSession;
    use TraitsSchoolSession;
    protected $schoolSessionRepository;
    protected $promotionRepository;

    public function __construct(
        SchoolSessionInterface $schoolSessionRepository,
        PromotionRepository $promotionRepository
    ) {
        $this->schoolSessionRepository = $schoolSessionRepository;
        $this->promotionRepository = $promotionRepository;
    }

    /**
     * Show students from previous session
     */
    public function create(Request $request)
    {
        $level = $request->query('level');
        if (!$level) {
            return back()->withError('Level not specified.');
        }
        $previousSession = $this->schoolSessionRepository->getPreviousSession();
        if (!$previousSession) {
            return back()->withError('No previous session found.');
        }
        // Get all distinct levels from previous session for the select dropdown
        $levels = Students::where('session_id', $previousSession['id'])
            ->distinct()
            ->pluck('level')
            ->map(fn($l) => ['name' => $l]) // convert to array so Blade can use $level['name']
            ->toArray();
        // Get students for the currently selected level
        $students = Students::where('session_id', $previousSession['id'])
            ->where('level', $level)
            ->whereNotIn('id', function ($query) use ($previousSession) {
                $query->select('student_id')
                    ->from('promotions')
                    ->where('session_id', $this->schoolSessionRepository->getLatestSession()->id);
            }) // Exclude already promoted students
            ->paginate(10)
            ->appends(['level' => $level]); // Keep level in query string for pagination links

            // Delete all preview certificates before showing the promotion page
            $this->deleteAllPreviewCertificates();

        return view('promotions.promote', [
            'students' => $students,
            'level'    => $level,
            'levels'   => $levels,
        ]);
    }
    
    public function index()
    {
        $previousSession = $this->schoolSessionRepository->getPreviousSession();
        $currentSession  = $this->schoolSessionRepository->getLatestSession();
        if (!$previousSession) {
            return back()->withError('No previous session found.');
        }
        $levels = [];
        // Get all distinct levels from previous session
        $levelNames = Students::where('session_id', $previousSession->id)
            ->distinct()
            ->pluck('level');
        foreach ($levelNames as $levelName) {
            // Get all student IDs in this level for previous session
            $studentIds = Students::where('session_id', $previousSession->id)
                ->where('level', $levelName)
                ->where('is_inactive', 0)
                ->pluck('id');
            // Count students in that level
            $studentsCount = $studentIds->count();
            // Count how many of these students have already been promoted in current session
            $promotedCount = Promotion::where('session_id', $currentSession->id)
                ->whereIn('student_id', $studentIds)
                ->count();
            // Mark as promoted ONLY if all students are promoted
            $alreadyPromoted = $promotedCount === $studentsCount;
            $levels[] = [
                'name'     => $levelName,
                'count'    => $studentsCount,
                'promoted' => $alreadyPromoted
            ];
        }
        return view('promotions.index', compact('levels'));
    }
    /**
     * 
     * Store Promotion
     */
    public function store(Request $request)
    {
        $latestSession = $this->schoolSessionRepository->getLatestSession();
        try {
            foreach ($request->level as $studentId => $newLevel) {
                $this->promotionRepository->promoteStudent(
                    $studentId,
                    $newLevel,
                    $latestSession->id
                );
            }
            return back()->with('status', 'Students promoted successfully!');
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
    }
    public function bulkPromote(Request $request)
    {
        $request->validate([
            'student_ids' => 'required|array',
            'new_level'   => 'required|string',
        ]);
        $studentIds = $request->student_ids;
        $newLevel   = $request->new_level;
        $currentSessionId = session('browse_session_id') ?? $this->schoolSessionRepository->getLatestSession()->id;
        foreach ($studentIds as $studentId) {
            Promotion::updateOrCreate(
                [
                    'student_id' => $studentId,
                    'session_id' => $currentSessionId,
                ],
                [
                    'level'      => $newLevel,
                ]
            );
        }
        return redirect()->route('promotions.list')->with('status', 'Students promoted successfully.');
    }

    public function previewCertificates($studentId)
    {
        $user = Auth::user();
        $previousSession = $this->schoolSessionRepository->getPreviousSession();
        $session_year = $previousSession ? $previousSession->session_name : '';

        // Get the student
        $student = Students::with('schoolInfo','promotions')->find($studentId);

        if (!$student) {
            return redirect()->back()->with('error', __('localizationkeys.StudentNotFound'));
        }

        $promotion = $student->promotions->first();

        // Delete old preview certificate if exists
        $existingCertificate = StudentCertificate::where('student_id', $student->id)
            ->where('session_id', $student->session_id)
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
        $session_year = $previousSession ? $previousSession->session_name : '';
        $studentIds = $request->input('student_ids', []);
        $filePaths = [];
        foreach ($studentIds as $id) {
            $student = Students::with('schoolInfo','promotions','parentInfo','township')->find($id);
            if (!$student) continue;
            $promotion = $student->promotions->first();
            // Delete old certificate
            $existingCertificate = StudentCertificate::where('student_id', $student->id)
                ->where('session_id', $student->session_id)
                ->first();
            if ($existingCertificate) {
                if ($existingCertificate->file_path && Storage::disk('public')->exists($existingCertificate->file_path)) {
                    Storage::disk('public')->delete($existingCertificate->file_path);
                }
                $existingCertificate->delete();
            }
            // Generate new certificate
            $data = $this->generateCertificate($student, $session_year, false);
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
        $year =NumberHelper::ConvertNoEngToMm($session_year);
        $dob =NumberHelper::ConvertNoEngToMm($student->dob->format('d-m-Y'));
        $printedDate =NumberHelper::ConvertNoEngToMm(now()->format('d-m-Y'));
        $certificateNo = 'CERT-' . now()->format('Ymd') . '-' . $student->id;
        $dobWords =NumberHelper::convertMmDateToWords(NumberHelper::formatByLocale($student->dob->format('d-m-Y')));
        $dobDay =NumberHelper::convertMmDayToWords(NumberHelper::formatByLocale($student->dob->format('d-m-Y')));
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
        $img->text($student->parentInfo->father_name , 100,246, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        $img->text($student->parentInfo->father_name , 600,243, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });
        
        // Set Student Name value X/Y position and style
        $img->text($student->student_name, 350,246, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        $img->text($student->student_name, 900,243, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        // Set Year value X/Y position and style
        $img->text($year, 250,276, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        $img->text($year, 1170,243, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        // Set Township Name value X/Y position and style
        $img->text($student->township->township_name, 80,310, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        $img->text($student->township->township_name,  640,290, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        // Set School Name value X/Y position and style
        $img->text($student->schoolInfo->school_name, 240,310, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        $img->text($student->schoolInfo->school_name, 835,293, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        // Set Student Name value X/Y position and style
        $img->text($student->student_name, 120,530, function ($font) use ($fontPath) {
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

        $img->text($student->student_name, 860,480, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        // Set Date of Birth value X/Y position and style
        $img->text($dob, 738, 525, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        $img->text($dobWords, 1100, 528, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        $img->text($dobDay, 540, 575, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        $img->text($dob, 383, 560, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        $img->text($dobWords, 320, 590, function ($font) use ($fontPath) {
            $font->file($fontPath);
            $font->size(18);
            $font->color('#000000');
            $font->align('center');
        });

        $img->text($dobDay, 115, 623, function ($font) use ($fontPath) {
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

        if($isPreview) {
            $filePath = 'students/certificates/preview_certificate/'. $student->id . '_preview.png';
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
        try{
            $absolueFilePath = 'students\\certificates\\preview_certificate\\';
            $files = Storage::disk('public')->allFiles($absolueFilePath);
            Storage::disk('public')->delete($files);

        } catch (\Exception $e) {
            return false;     
        }
        return true;
    }
}
