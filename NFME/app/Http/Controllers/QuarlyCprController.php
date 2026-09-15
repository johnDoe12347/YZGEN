<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use App\Traits\SchoolSession;
use App\Interfaces\SchoolSessionInterface;
use App\Interfaces\UserInterface;
use App\Repositories\UserRepository;
use App\Interfaces\SchoolClassInterface;
use App\Repositories\QuarlyCprRepository;
use App\Models\ChapterEndType;
use App\Interfaces\CourseInterface;
use App\Models\Mark;
use App\Models\QuarlyCpr;
use App\Models\StudentParentInfo;
use App\Models\User;

class QuarlyCprController extends Controller
{
    use SchoolSession;

    protected $userRepository;
    protected $schoolClassRepository;
    protected $schoolSessionRepository;
    protected $courseRepository;

    public function __construct(
        UserRepository $userRepository,
        SchoolClassInterface $schoolClassRepository,
        SchoolSessionInterface $schoolSessionRepository,
        CourseInterface $courseRepository,
    ) {
        $this->userRepository = $userRepository;
        $this->schoolClassRepository = $schoolClassRepository;
        $this->schoolSessionRepository = $schoolSessionRepository;
        $this->courseRepository = $courseRepository;
    }

    public function create(Request $request)
    {
        $class_id = $request->query('class_id');
        $student_id = $request->query('student_id');
        $current_session_id = $this->getSchoolCurrentSession();
        //  Get all classes and chapter end types
        $school_classes = $this->schoolClassRepository->getAllBySession($current_session_id);
        $chapter_end_types = ChapterEndType::orderBy('display_order')->get();
        //  Get courses & students
        $courses = $this->courseRepository->getByClassId($class_id);
        $students_dropdown = $this->userRepository->getStudentsByStudentId($current_session_id, $class_id);
        $students_table = $this->userRepository->getStudentsByStudentId($current_session_id, $class_id, $student_id);
        //  Fetch marks for this class/session
        $marksData = Mark::select('marks.student_id', 'marks.course_id', 'marks.marks as score', 'exams.chapter_end_type_id')
            ->join('exams', 'marks.exam_id', '=', 'exams.id')
            ->where('marks.class_id', $class_id)
            ->where('marks.session_id', $current_session_id)
            ->get();
        //  Build nested array: [student_id][course_id][chapter_end_type_id] => ['mark'=>..., 'grade'=>..., 'notes'=>...]
        $students_with_cprs = [];
        foreach ($marksData as $mark) {
            $students_with_cprs[$mark->student_id][$mark->course_id][$mark->chapter_end_type_id] = [
                'mark' => $mark->score,
                'grade' => $this->convertMarkToGrade($mark->score),
            ];
        }
        // Calculate overall grade per course (majority grade)
        foreach ($students_with_cprs as $studentId => $studentCourses) {
            foreach ($studentCourses as $courseId => $chapterTypes) {
                $grades = array_column($chapterTypes, 'grade');
                $overallGrade = $this->majorityGradeFromArray($grades);

                $students_with_cprs[$studentId][$courseId]['averageGrade'] = [
                    'grade' => $overallGrade
                ];
            }
        }
        return view('quarlyCpr.create', [
            'school_classes' => $school_classes,
            'chapter_end_types' => $chapter_end_types,
            'students_with_cprs' => $students_with_cprs,
            'students_dropdown' => $students_dropdown,
            'students_table' => $students_table,
            'courses' => $courses,
            'class_id' => $class_id,
            'student_id' => $student_id,
        ]);
    }

    public function store(Request $request, QuarlyCprRepository $cprRepo)
    {
        $class_id = $request->input('class_id');
        $notes = $request->input('notes', []);
        $current_session_id = $this->getSchoolCurrentSession();
        $rows = [];
        $teacherId = auth()->user()->id;
        foreach ($request->student_cpr as $studentId => $courses) {
            // dd($studentId);
            $studentParentInfo = StudentParentInfo::where('student_id', $studentId)->get();
            $guardianName = $studentParentInfo[0]->father_name;
            // dd($guardianName);
            foreach ($courses as $courseId => $chapterEndTypes) {
                $overallGrade = $chapterEndTypes['overall_average_grade'] ?? null;
                foreach ($chapterEndTypes as $chapterEndTypeId => $data) {
                    if ($chapterEndTypeId === 'overall_average_grade') continue;
                    $mark = $data['mark'] ?? null;
                    $grade = $data['grade'] ?? null;
                    $note = $request->notes[$studentId][$courseId] ?? null;
                    if (!empty($grade)) {
                        $rows[] = [
                            'student_id' => $studentId,
                            'class_id' => $class_id,
                            'course_id' => $courseId,
                            'chapter_end_type_id' => $chapterEndTypeId,
                            'grade' => $grade,
                            'notes' => $note,
                            'teacher_id' => $teacherId,
                            'session_id' => $current_session_id,
                            'guardian_name' => $guardianName,
                            'marks' => $mark,
                            'overall_grade_average' => $overallGrade
                        ];
                    }
                }
            }
        }

        $cprRepo->create($rows);

        return redirect()->route('quarly-cpr.index')
            ->with('success', 'Quarterly CPR saved successfully!');
    }

    public function index(Request $request, QuarlyCprRepository $quarlyCprRepo)
    {
        $class_id = $request->query('class_id');
        $search = $request->query('search');
        $chapter_end_type_id = $request->query('chapter_end_type_id');
        $current_session_id = $this->getSchoolCurrentSession();
        $school_classes = $this->schoolClassRepository->getAllBySession($current_session_id);
        $chapter_end_types = ChapterEndType::orderBy('display_order')->get();
        $quarlyCprs = $quarlyCprRepo->getBySessionAndClass($current_session_id, $class_id, $search, $chapter_end_type_id);
        return view('quarlyCpr.index', [
            'school_classes' => $school_classes,
            'cprs' => $quarlyCprs,
            'chapter_end_types' => $chapter_end_types,
            'class_id' => $class_id,
            'search' => $search,
        ]);
    }

    public function destroy($id)
    {
        $cpr = QuarlyCpr::findOrFail($id);
        $cpr->delete();
        return redirect()->back()->with('success', 'Quarterly CPR deleted successfully!');
    }

    public function edit($id)
    {
        $cpr = QuarlyCpr::with(['student', 'class', 'course', 'chapterEndType'])->findOrFail($id);
        $chapterEndTypes = ChapterEndType::orderBy('display_order')->get();

        return view('quarlyCpr.edit', compact('cpr', 'chapterEndTypes'));
    }

    public function update(Request $request, $id)
    {
        $cpr = QuarlyCpr::findOrFail($id);

        $request->validate([
            'grade' => 'required|in:A,B,C,D',
            'notes' => 'nullable|string',
            'chapter_end_type_id' => 'required|exists:chapter_end_types,id',
        ]);
        $notes = $request->notes;
        $cpr->notes = $notes;
        $cpr->grade = $request->grade;
        $cpr->chapter_end_type_id = $request->chapter_end_type_id;
        $cpr->save();

        return redirect()->route('quarly-cpr.index')
            ->with('success', 'Quarterly CPR updated successfully.');
    }

    private function convertMarkToGrade($mark)
    {
        if ($mark >= 80) return 'A';
        if ($mark >= 60) return 'B';
        if ($mark >= 40) return 'C';
        return 'D';
    }

    private function majorityGradeFromArray(array $grades): string
    {
        // filter out '-' values
        $grades = array_filter($grades, function ($grade) {
            return in_array($grade, ['A', 'B', 'C', 'D']);
        });

        // if no valid grades left, return empty string
        if (empty($grades)) {
            return '';
        }
        $counts = array_count_values($grades);
        $maxCount = max($counts);

        // find candidates that have the max count
        $candidates = array_keys(array_filter($counts, function ($v) use ($maxCount) {
            return $v === $maxCount;
        }));

        // priority order
        $priority = ['A', 'B', 'C', 'D'];

        // pick highest priority among candidates
        foreach ($priority as $p) {
            if (in_array($p, $candidates, true)) {
                return $p;
            }
        }

        // fallback (shouldn't happen)
        return $candidates[0] ?? '';
    }
}
