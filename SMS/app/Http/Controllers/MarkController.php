<?php

namespace App\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Models\Mark;
use Illuminate\Http\Request;
use App\Traits\SchoolSession;
use App\Interfaces\UserInterface;
use App\Interfaces\CourseInterface;
use App\Interfaces\SectionInterface;
use App\Repositories\ExamRepository;
use App\Repositories\MarkRepository;
use App\Traits\AssignedTeacherCheck;
use App\Interfaces\SemesterInterface;
use App\Interfaces\SchoolClassInterface;
use App\Repositories\GradeRuleRepository;
use App\Interfaces\SchoolSessionInterface;
use App\Interfaces\AcademicSettingInterface;
use App\Models\ChapterEndType;
use App\Repositories\GradingSystemRepository;
use App\Repositories\ExamRuleRepository;
use App\Models\Exam;
use App\Models\Semester;

class MarkController extends Controller
{
    use SchoolSession, AssignedTeacherCheck;

    protected $academicSettingRepository;
    protected $userRepository;
    protected $schoolClassRepository;
    protected $schoolSectionRepository;
    protected $courseRepository;
    protected $semesterRepository;
    protected $schoolSessionRepository;
    protected $examRepository;
    protected $examRuleRepository;
    protected $markRepository;

    public function __construct(
        AcademicSettingInterface $academicSettingRepository,
        UserInterface $userRepository,
        SchoolSessionInterface $schoolSessionRepository,
        SchoolClassInterface $schoolClassRepository,
        SectionInterface $schoolSectionRepository,
        CourseInterface $courseRepository,
        SemesterInterface $semesterRepository,
        ExamRepository $examRepository,
        ExamRuleRepository $examRuleRepository,
        MarkRepository $markRepository
    ) {
        $this->academicSettingRepository = $academicSettingRepository;
        $this->userRepository = $userRepository;
        $this->schoolSessionRepository = $schoolSessionRepository;
        $this->schoolClassRepository = $schoolClassRepository;
        $this->schoolSectionRepository = $schoolSectionRepository;
        $this->courseRepository = $courseRepository;
        $this->semesterRepository = $semesterRepository;
        $this->examRepository = $examRepository;
        $this->examRuleRepository = $examRuleRepository;
        $this->markRepository = $markRepository;
    }
    /**
     * Display a listing of the resource.
     *
     * @param  \Illuminate\Http\Request  $request
     * @return \Illuminate\Http\Response
     */
    public function index(Request $request)
    {
        $class_id = $request->query('class_id', 0);
        $section_id = $request->query('section_id', 0);
        $course_id = $request->query('course_id', 0);
        $semester_id = $request->query('semester_id', 0);
        $current_school_session_id = $this->getSchoolCurrentSession();
        $semesters = $this->semesterRepository->getAll($current_school_session_id);
        $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);
        $markRepository = new MarkRepository();
        $marks = $markRepository->getAllFinalMarks($current_school_session_id, $semester_id, $class_id, $section_id, $course_id);
        $gradingSystemRepository = new GradingSystemRepository();
        $gradingSystem = $gradingSystemRepository->getGradingSystem($current_school_session_id, $semester_id, $class_id);
        $gradeRulesRepository = new GradeRuleRepository();
        $gradingSystemRules = $gradeRulesRepository->getAll($current_school_session_id, $gradingSystem->id);
        foreach ($marks as $mark_key => $mark) {
            foreach ($gradingSystemRules as $key => $gradingSystemRule) {
                if ($mark->final_marks >= $gradingSystemRule->start_at && $mark->final_marks <= $gradingSystemRule->end_at) {
                    $marks[$mark_key]['point'] = $gradingSystemRule->point;
                    $marks[$mark_key]['grade'] = $gradingSystemRule->grade;
                }
            }
        }
        $data = [
            'current_school_session_id' => $current_school_session_id,
            'semesters'                 => $semesters,
            'classes'                   => $school_classes,
            'marks'                     => $marks,
            'grading_system_rules'      => $gradingSystemRules,
        ];
        return view('marks.results', $data);
    }

    /**
     * Show the form for creating a new resource.
     *
     * @param  \Illuminate\Http\Request  $request
     * @return \Illuminate\Http\Response
     */
    public function create(Request $request)
    {
        $user = auth()->user();
        $class_id = $request->query('class_id');
        $section_id = $request->query('section_id');
        $course_id = $request->query('course_id');
        $semester_id = $request->query('semester_id', 0);
        $chapterEndTypeId       = $request->query('chapter_end_type_id');
        $chapterEndTypeName = ChapterEndType::all();
        try {
            $current_school_session_id = $this->getSchoolCurrentSession();
            $academic_setting = $this->academicSettingRepository->getAcademicSetting();
            if ($user->role === 'Teacher') {
                $school_classes = $this->schoolClassRepository->getClassesByTeacher($user->id, $current_school_session_id);
            } else {
                $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);
            }
            $exams = $this->examRepository->getExamByMonth($current_school_session_id, $semester_id, $class_id, $chapterEndTypeId);
            $exam_ids = $exams->pluck('id')->toArray();
            $markRepository = new MarkRepository();
            if ($semester_id == 0) {
                $semester_id = Semester::where('session_id', $current_school_session_id)->value('id');
            }
            $sectionStudents = $this->userRepository->getAllStudentsForMarks($current_school_session_id, $class_id, $section_id);
            $studentsWithMarks = $markRepository->getAll($current_school_session_id, $semester_id, $class_id, $section_id, $course_id, $exam_ids);
            $studentsWithMarks = $studentsWithMarks->groupBy('student_id');
            $final_marks_submitted = false;
            $final_marks_submit_count = $markRepository->getFinalMarksCount($current_school_session_id, $semester_id, $class_id, $section_id, $course_id);
            if ($final_marks_submit_count > 0) {
                $final_marks_submitted = true;
            }
            $data = [
                'academic_setting'          => $academic_setting,
                'exams'                     => $exams,
                'students_with_marks'       => $studentsWithMarks,
                'class_id'                  => $class_id,
                'section_id'                => $section_id,
                'course_id'                 => $course_id,
                'semester_id'               => $semester_id,
                'final_marks_submitted'     => $final_marks_submitted,
                'sectionStudents'           => $sectionStudents,
                'current_school_session_id' => $current_school_session_id,
                'school_classes'            => $school_classes,
                'chapter_end_name'                 => $chapterEndTypeName
            ];
            return view('marks.create', $data);
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
    }

    /**
     * Show the form for creating a new resource.
     *
     * @param  \Illuminate\Http\Request  $request
     * @return \Illuminate\Http\Response
     */
    public function showFinalMark(Request $request)
    {
        $class_id = $request->query('class_id');
        $section_id = $request->query('section_id');
        $course_id = $request->query('course_id');
        $semester_id = $request->query('semester_id', 0);
        $current_school_session_id = $this->getSchoolCurrentSession();
        $markRepository = new MarkRepository();
        $studentsWithMarks = $markRepository->getAll($current_school_session_id, $semester_id, $class_id, $section_id, $course_id);
        $studentsWithMarks = $studentsWithMarks->groupBy('student_id');

        $data = [
            'students_with_marks'       => $studentsWithMarks,
            'class_id'                  => $class_id,
            'class_name'                => $request->query('class_name'),
            'section_id'                => $section_id,
            'section_name'              => $request->query('section_name'),
            'course_id'                 => $course_id,
            'course_name'               => $request->query('course_name'),
            'semester_id'               => $semester_id,
            'current_school_session_id' => $current_school_session_id,
        ];

        return view('marks.submit-final-marks', $data);
    }

    /**
     * Store a newly created resource in storage.
     *
     * @param  \Illuminate\Http\Request  $request
     * @return \Illuminate\Http\Response
     */


    public function store(Request $request)
    {
        $current_school_session_id = $this->getSchoolCurrentSession();
        $request->validate([
            'student_mark' => 'required|array',
            'class_id' => 'required|integer',
            'section_id' => 'required|integer',
            'session_id' => 'required|integer',
            'chapter_end_type_id' => 'required|integer',
        ]);

        $rows = [];

        foreach ($request->student_mark as $student_id => $marks) {
            foreach ($marks as $exam_id => $mark) {
                if ($mark === null || $mark === '') continue;

                //Fetch course_id from the Exam model
                $exam = Exam::find($exam_id);
                if (!$exam) {
                    continue; // Skip if exam not found
                }
                $hasRule = $this->examRuleRepository->hasRule($exam_id);

                if (!$hasRule) {
                    return back()
                        ->withErrors(['error' => 'Please add exam rules based on class before you gives the mark.'])
                        ->withInput();
                }

                $rows[] = [
                    'class_id' => $request->class_id,
                    'student_id' => $student_id,
                    'marks' => $mark,
                    'section_id' => $request->section_id,
                    'course_id' => $exam->course_id,
                    'session_id' => $request->session_id,
                    'exam_id' => $exam_id
                ];
            }
        }
        try {
            $markRepository = new MarkRepository();
            $markRepository->create($rows);

            return back()->with('status', 'Saving marks was successful!');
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
    public function storeFinalMark(Request $request)
    {
        $current_school_session_id = $this->getSchoolCurrentSession();

        $this->checkIfLoggedInUserIsAssignedTeacher($request, $current_school_session_id);
        $rows = [];
        foreach ($request->calculated_mark as $id => $cmark) {
            $row = [];
            $row['class_id'] = $request->class_id;
            $row['student_id'] = $id;
            $row['calculated_marks'] = $cmark;
            $row['final_marks'] = $request->final_mark[$id];
            $row['note'] = $request->note[$id];
            $row['section_id'] = $request->section_id;
            $row['course_id'] = $request->course_id;
            $row['session_id'] = $request->session_id;
            $row['semester_id'] = $request->semester_id;

            $rows[] = $row;
        }
        try {
            $markRepository = new MarkRepository();
            $markRepository->storeFinalMarks($rows);

            return back()->with('status', 'Submitting final marks was successful!');
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
    }

    /**
     * Display the specified resource.
     *
     * @return \Illuminate\Http\Response
     */
    public function showCourseMark(Request $request)
    {
        $session_id = $request->query('session_id');
        $semester_id = $request->query('semester_id');
        $class_id = $request->query('class_id');
        $section_id = $request->query('section_id');
        $course_id = $request->query('course_id');
        $course_name = $request->query('course_name');
        $student_id = $request->query('student_id');
        $markRepository = new MarkRepository();
        $marks = $markRepository->getAllByStudentId($session_id, $semester_id, $class_id, $section_id, $course_id, $student_id);
        $finalMarks = $markRepository->getAllFinalMarksByStudentId($session_id, $student_id, $semester_id, $class_id, $section_id, $course_id);
        if (!$finalMarks) {
            return abort(404);
        }
        $gradingSystemRepository = new GradingSystemRepository();
        $gradingSystem = $gradingSystemRepository->getGradingSystem($session_id, $semester_id, $class_id);
        if (!$gradingSystem) {
            return abort(404);
        }
        $gradeRulesRepository = new GradeRuleRepository();
        $gradingSystemRules = $gradeRulesRepository->getAll($session_id, $gradingSystem->id);
        if (!$gradingSystemRules) {
            return abort(404);
        }
        foreach ($finalMarks as $mark_key => $mark) {
            foreach ($gradingSystemRules as $key => $gradingSystemRule) {
                if ($mark->final_marks >= $gradingSystemRule->start_at && $mark->final_marks <= $gradingSystemRule->end_at) {
                    $finalMarks[$mark_key]['point'] = $gradingSystemRule->point;
                    $finalMarks[$mark_key]['grade'] = $gradingSystemRule->grade;
                }
            }
        }
        $data = [
            'marks' => $marks,
            'final_marks'   => $finalMarks,
            'course_name' => $course_name,
        ];
        return view('marks.student', $data);
    }

    /**
     * Show the form for editing the specified resource.
     *
     * @param  \App\Models\Mark  $mark
     * @return \Illuminate\Http\Response
     */
    public function edit(Mark $mark)
    {
        return view('marks.edit', compact('mark'));
    }
    /**
     * Update the specified resource in storage.
     *
     * @param  \Illuminate\Http\Request  $request
     * @param  \App\Models\Mark  $mark
     * @return \Illuminate\Http\Response
     */
    public function update(Request $request, Mark $mark)
    {
        $request->validate([
            'marks' => 'required|numeric|min:0|max:100',
        ]);
        $mark->update([
            'marks' => $request->marks,
        ]);
        return redirect()->route('marks.view')->with('success', 'Mark updated successfully.');
    }

    /**
     * Remove the specified resource from storage.
     *
     * @param  \App\Models\Mark  $mark
     * @return \Illuminate\Http\Response
     */
    public function destroy(Mark $mark)
    {
        try {
            $mark->delete();
            return redirect()->back()->with('success', 'Mark deleted successfully.');
        } catch (\Exception $e) {
            return redirect()->back()->withError('Failed to delete mark: ' . $e->getMessage());
        }
    }

    //view mark
    public function viewMarks(Request $request)
    {    
        $user = auth()->user();
        $class_id = $request->query('class_id');
        $chapter_end_type_id = $request->query('chapter_end_type_id');
        $current_school_session_id = $this->getSchoolCurrentSession();
        if ($user->role === 'Teacher') {
            $school_classes = $this->schoolClassRepository->getClassesByTeacher($user->id, $current_school_session_id);
        } else {
            $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);
        }

        if ($user->role === 'Student') {
            $marks = app(MarkRepository::class)->getMarksByStudent($user->id, $class_id, $chapter_end_type_id);
        } else {
            $marks = app(MarkRepository::class)->getMarksByClassAndMonth($class_id, $chapter_end_type_id);
        }
        $chapter_end_name = ChapterEndType::all();
        foreach ($marks as $index => $markObj) {
            if (isset($markObj->marks) && is_numeric($markObj->marks)) {
                $marks[$index]->grade = $this->markRepository->
                calculateGradeByGradeRules($current_school_session_id,$markObj->class_id, $markObj->course_id, $markObj->marks);
            }
        }
        return view('marks.view', compact('marks', 'class_id', 'school_classes', 'chapter_end_name'));
    }

    function getGrade($mark)
    {
        if ($mark >= 80) {
            return 'A';
        } elseif ($mark >= 60 && $mark <= 79) {
            return 'B';
        } elseif ($mark >= 40 && $mark <= 59) {
            return 'C';
        } else {
            return 'D';
        }
    }

    function getGradeDescription($mark)
    {
        if ($mark >= 80) {
            return 'အလွန်ကောင်း';
        } elseif ($mark >= 60 && $mark <= 79) {
            return 'ကောင်း';
        } elseif ($mark >= 40 && $mark <= 59) {
            return 'သာမန်';
        } else {
            return 'ထပ်မံကြိုးစားရန်လို';
        }
    }
}
