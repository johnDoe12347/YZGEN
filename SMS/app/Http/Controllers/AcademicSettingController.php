<?php

namespace App\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\Request;
use App\Traits\SchoolSession;
use App\Interfaces\UserInterface;
use App\Interfaces\CourseInterface;
use App\Interfaces\SectionInterface;
use App\Interfaces\SemesterInterface;
use App\Interfaces\SchoolClassInterface;
use App\Interfaces\SchoolSessionInterface;
use App\Interfaces\AcademicSettingInterface;
use App\Http\Requests\AttendanceTypeUpdateRequest;
use App\Models\City;
use Carbon\Carbon;

class AcademicSettingController extends Controller
{
    use SchoolSession;
    protected $academicSettingRepository;
    protected $schoolSessionRepository;
    protected $schoolClassRepository;
    protected $schoolSectionRepository;
    protected $userRepository;
    protected $courseRepository;
    protected $semesterRepository;

    public function __construct(
        AcademicSettingInterface $academicSettingRepository,
        SchoolSessionInterface $schoolSessionRepository,
        SchoolClassInterface $schoolClassRepository,
        SectionInterface $schoolSectionRepository,
        UserInterface $userRepository,
        CourseInterface $courseRepository,
        SemesterInterface $semesterRepository
    ) {
        // $this->middleware(['can:view academic settings']);

        $this->academicSettingRepository = $academicSettingRepository;
        $this->schoolSessionRepository = $schoolSessionRepository;
        $this->schoolClassRepository = $schoolClassRepository;
        $this->schoolSectionRepository = $schoolSectionRepository;
        $this->userRepository = $userRepository;
        $this->courseRepository = $courseRepository;
        $this->semesterRepository = $semesterRepository;
    }

    /**
     * Display a listing of the resource.
     *
     * @return \Illuminate\Http\Response
     */
    public function create()
    {
        return view('teachers.add');
    }
    public function index()
    {
        $current_school_session_id = $this->getSchoolCurrentSession();
        $latest_school_session = $this->schoolSessionRepository->getLatestSession();
        $academic_setting = $this->academicSettingRepository->getAcademicSetting();
        $school_sessions = $this->schoolSessionRepository->getAll();
        $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);
        $school_sections = $this->schoolSectionRepository->getAllBySession($current_school_session_id);
        $teachers = $this->userRepository->getAllTeachers();
        $courses = $this->courseRepository->getAll($current_school_session_id);
        $semesters = $this->semesterRepository->getAll($current_school_session_id);
        $academic_period = $this->academicSettingRepository
                        ->getAcademicPeriod($current_school_session_id);
        $cities = City::all();

         //Auto bind start and end dates based on current session
        $current_session = $school_sessions->where('id', $current_school_session_id)->first();

        $startDate = null;
        $endDate = null;
        $academicperiodname = null;

         if ($academic_period) {
            // Use UPDATED values from DB
            $startDate = $academic_period->start_date;
            $endDate = $academic_period->end_date;
            $academicperiodname = $academic_period->semester_name;
        } else {
            // Fallback: generate from session year
            $current_session = $school_sessions
                ->where('id', $current_school_session_id)
                ->first();
            if ($current_session) {
                $years = explode('-', $current_session->session_name);
                $startYear = $years[0] ?? null;
                $endYear   = $years[1] ?? null;
                $startDate = $startYear ? $startYear . '-07-01' : null;
                $endDate   = $endYear ? $endYear . '-03-31' : null;
                $academicperiodname = $current_session->session_name . ' Academic Period';
            }
        }
        $data = [
            'current_school_session_id' => $current_school_session_id,
            'latest_school_session_id'  => $latest_school_session->id,
            'academic_setting'          => $academic_setting,
            'school_sessions'           => $school_sessions,
            'school_classes'            => $school_classes,
            'school_sections'           => $school_sections,
            'teachers'                  => $teachers,
            'courses'                   => $courses,
            'semesters'                 => $semesters,
            'cities'                   => $cities,
            'academic_period'           => $academic_period,
            'academicperiodname'        => $academicperiodname,
            'startDate'                 => $startDate,
            'endDate'                   => $endDate,
        ];
        // dd($data);
        return view('academics.settings', $data);
    }

    /**
     * Update the specified resource in storage.
     *
     * @param  AttendanceTypeUpdateRequest  $request
     * @return \Illuminate\Http\Response
     */
    public function updateAttendanceType(AttendanceTypeUpdateRequest $request)
    {
        try {
            $this->academicSettingRepository->updateAttendanceType($request->validated());
            return back()->with('status', 'Attendance type update was successful!');
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
    }

    public function updateFinalMarksSubmissionStatus(Request $request)
    {
        try {
            $this->academicSettingRepository->updateFinalMarksSubmissionStatus($request);
            return back()->with('status', 'Final marks submission status update was successful!');
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
    }

    public function viewAcademicPeriod(Request $request)
    {
        try {
            $current_school_session_id = $this->getSchoolCurrentSession();
            $academic_period = $this->academicSettingRepository->getAcademicPeriod($current_school_session_id);
            if ($academic_period) {
                $academic_period->start_date = Carbon::parse($academic_period->start_date);
                $academic_period->end_date = Carbon::parse($academic_period->end_date);
            }
            return view('academics.academic_period_view', compact('academic_period'));
        } catch (\Exception $e) {
            return back()->withErrors($e->getMessage());
        }
    }

    public function edit($academic_period_id)
    {
        try {
            $academic_period = $this->academicSettingRepository->findAcademicPeriodById($academic_period_id);
             if ($academic_period) {
                $academic_period->start_date = Carbon::parse($academic_period->start_date);
                $academic_period->end_date = Carbon::parse($academic_period->end_date);
            }
            return view('academics.academic_period_edit', compact('academic_period'));
        } catch (\Exception $e) {
            return back()->withErrors($e->getMessage());
        }
    }

    public function update(Request $request, $academic_period_id)
    {
        try {
            $request->validate([
                'semester_name' => 'required|string|max:255',
                'start_date'    => 'required|date_format:d-m-Y',
                'end_date'      => 'required|date_format:d-m-Y|after_or_equal:start_date',
            ]);
            $request->merge([
                'start_date' => \Carbon\Carbon::createFromFormat('d-m-Y', $request->input('start_date'))->format('Y-m-d'),
                'end_date'   => \Carbon\Carbon::createFromFormat('d-m-Y', $request->input('end_date'))->format('Y-m-d'),
            ]);
            $this->academicSettingRepository
                ->updateAcademicPeriod($academic_period_id, $request->only([
                    'semester_name',
                    'start_date',
                    'end_date'
                ]));

            return redirect()->route('academics.view')->with('success', __('localizationkeys.UpdatedAcademicPeriodSuccessfully'));
        } catch (\Exception $e) {
            return back()->withErrors($e->getMessage())->withInput();
        }
    }

}
