<?php

namespace App\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Requests\ExamStoreRequest;
use App\Models\ChapterEndType;
use App\Models\Exam;
use Illuminate\Http\Request;
use App\Traits\SchoolSession;
use App\Interfaces\SemesterInterface;
use App\Interfaces\SchoolClassInterface;
use App\Interfaces\SchoolSessionInterface;
use App\Models\ExamRule;
use App\Repositories\AssignedTeacherRepository;
use App\Repositories\ExamRepository;
use App\Helper\AcademicPeriodsValidator;
use Carbon\Carbon;

class ExamController extends Controller
{
    use SchoolSession;

    protected $schoolClassRepository;
    protected $semesterRepository;
    protected $schoolSessionRepository;
    protected $examRepository;
    protected $academicPeriodsValidator;

    public function __construct(SchoolSessionInterface $schoolSessionRepository, SchoolClassInterface $schoolClassRepository, SemesterInterface $semesterRepository, ExamRepository $examRepository,AcademicPeriodsValidator $academicPeriodsValidator)
    {
        $this->schoolSessionRepository = $schoolSessionRepository;
        $this->schoolClassRepository = $schoolClassRepository;
        $this->semesterRepository = $semesterRepository;
        $this->examRepository = $examRepository;
        $this->academicPeriodsValidator = $academicPeriodsValidator;
    }
    /**
     * Display a listing of the resource.
     *
     * @param  \Illuminate\Http\Request  $request
     * @return \Illuminate\Http\Response
     */
    public function index(Request $request)
    {
          $user = auth()->user();
        $class_id = $request->query('class_id', 0);
        $semester_id = $request->query('semester_id', 0);
        $current_school_session_id = $this->getSchoolCurrentSession();
        $semesters = $this->semesterRepository->getAll($current_school_session_id);

        if($user->role === 'Teacher'){
            $school_classes = $this->schoolClassRepository->getClassesByTeacher($user->id, $current_school_session_id);
        }else {
            $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);
        }
        
        $examRepository = new ExamRepository();
        $exams = $examRepository->getAll($current_school_session_id, $semester_id, $class_id);
        $assignedTeacherRepository = new AssignedTeacherRepository();
        $teacher_id = (auth()->user()->role == "Teacher") ? auth()->user()->id : 0;
        $teacherCourses = $assignedTeacherRepository->getTeacherCourses($current_school_session_id, $teacher_id, $semester_id);
        $isAlreadyDefinedExamRule = true;
        $data = [
            'current_school_session_id' => $current_school_session_id,
            'semesters'                 => $semesters,
            'classes'                   => $school_classes,
            'exams'                     => $exams,
            'teacher_courses'           => $teacherCourses,
            'isAlreadyDefinedExamRule' => $isAlreadyDefinedExamRule
        ];
        return view('exams.index', $data);
    }

    /**
     * Show the form for creating a new resource.
     *
     * @return \Illuminate\Http\Response
     */
    public function create()
    {
        $current_school_session_id = $this->getSchoolCurrentSession();
        $semesters = $this->semesterRepository->getAll($current_school_session_id);
        $examName = ChapterEndType::all();
        if (auth()->user()->role == "teacher") {
            $teacher_id = auth()->user()->id;
            $assigned_classes = $this->schoolClassRepository->getAllBySessionAndTeacher($current_school_session_id, $teacher_id);
            $school_classes = [];
            $i = 0;
            foreach ($assigned_classes as $assigned_class) {
                $school_classes[$i] = $assigned_class->schoolClass;
                $i++;
            }
        } else {
            $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);
        }
        $data = [
            'current_school_session_id' => $current_school_session_id,
            'semesters'=> $semesters,
            'classes'=> $school_classes,
            'exam_name'=> $examName
        ];
        return view('exams.create', $data);
    }

    /**
     * Store a newly created resource in storage.
     *
     * @param  ExamStoreRequest  $request
     * @return \Illuminate\Http\Response
     */
    public function store(ExamStoreRequest $request)
    {
        try {
            $session_id = $this->getSchoolCurrentSession();
            $examRepository = new ExamRepository();
            $startDate = Carbon::createFromFormat('d-m-Y g:i A', $request->start_date)->format('Y-m-d H:i:s');
            $endDate = Carbon::createFromFormat('d-m-Y g:i A', $request->end_date)->format('Y-m-d H:i:s');

            //checking the academic period validity based on the session id and start date and end date
            $isValidAcademicPeriod = $this->academicPeriodsValidator->IsVaildStartDateEndDateBySchoolSessionId($session_id, $request['start_date'], $request['end_date']);

            if (!$isValidAcademicPeriod) {
                return back()->with('error', "Exam date is outside the academic period.")->withInput();
            }
            $data = $request->validated();
            $data['start_date'] = $startDate;
            $data['end_date']   = $endDate;
            $data['session_id'] = $session_id;
            $examRepository->create($data);
            return back()->with('status', 'Exam creation was successful!');
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
    }

    public function edit(Exam $exam)
    {
        $current_school_session_id = $this->getSchoolCurrentSession();
        $semesters = $this->semesterRepository->getAll($current_school_session_id);
        $classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);

        return view('exams.edit', compact('exam', 'semesters', 'classes'));
    }

    /**
     * Update the specified resource in storage.
     *
     * @param  \Illuminate\Http\Request  $request
     * @param  \App\Models\Exam  $exam
     * @return \Illuminate\Http\Response
     */
    public function update(Request $request, Exam $exam)
    {
        $request->validate([
            'exam_name' => 'required|string|max:255',
            'start_date' => 'required|date_format:d-m-Y g:i A',
            'end_date' => 'required|date_format:d-m-Y g:i A|after:start_date',
        ]);

        try {
            $session_id = $this->getSchoolCurrentSession();
            $startDate = Carbon::createFromFormat('d-m-Y g:i A', $request->start_date)->format('Y-m-d H:i:s');
            $endDate = Carbon::createFromFormat('d-m-Y g:i A', $request->end_date)->format('Y-m-d H:i:s');

            $isValidAcademicPeriod = $this->academicPeriodsValidator
                ->IsVaildStartDateEndDateBySchoolSessionId($session_id, $request['start_date'], $request['end_date']);

            if (!$isValidAcademicPeriod) {
                return back()->with('error', "Exam date is outside the academic period.")->withInput();
            }

            $data = $request->all();
            $data['start_date'] = $startDate;
            $data['end_date']   = $endDate;
            $data['session_id'] = $session_id;

            $exam->update($data);

            return redirect()->route('exam.list')->with('status', 'Exam updated successfully!');
        } catch (\Exception $e) {
            return back()->withError($e->getMessage())->withInput();
        }
    }

    public function destroy($id)
    {
        try {
            $this->examRepository->deleteExam($id);
            return back()->with('status', 'Exam deleted successfully!');
        } catch (\Exception $e) {
            \Log::error("Error deleting exam: " . $e->getMessage());
            return back()->with('error', "We can't delete this record because it is being used by another program.");
        }
    }
}
