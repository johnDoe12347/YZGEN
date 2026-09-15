<?php
namespace App\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\Request;
use App\Traits\SchoolSession;
use App\Interfaces\SemesterInterface;
use App\Interfaces\SchoolSessionInterface;
use App\Http\Requests\TeacherAssignRequest;
use App\Models\AssignedTeacher;
use App\Repositories\AssignedTeacherRepository;
use App\Models\SchoolClass;
use App\Models\Course;
use App\Models\User;
use App\Interfaces\UserInterface;
use App\Interfaces\CourseInterface;
use App\Interfaces\SchoolClassInterface;

class AssignedTeacherController extends Controller
{
    use SchoolSession;
    protected $schoolSessionRepository;
    protected $semesterRepository;
    protected $userRepository;
    protected $courseRepository;
    protected $schoolClassRepository;

    /**
    * Create a new Controller instance
    * 
    * @param SchoolSessionInterface $schoolSessionRepository
    * @return void
    */
    public function __construct(SchoolSessionInterface $schoolSessionRepository,
    SemesterInterface $semesterRepository,UserInterface $userRepository,SchoolClassInterface $schoolClassRepository,
        CourseInterface $courseRepository) {
        $this->schoolSessionRepository = $schoolSessionRepository;
        $this->semesterRepository = $semesterRepository;
        $this->userRepository = $userRepository;
        $this->courseRepository = $courseRepository;
        $this->schoolClassRepository = $schoolClassRepository;
    }
    /**
     * Display a listing of the resource.
     *
     * @return \Illuminate\Http\Response
     */

    /**
     * Display a listing of the resource.
     *
     * @param  CourseStoreRequest $request
     * @return \Illuminate\Http\Response
     */
    public function getTeacherCourses(Request $request)
    {
        $teacher_id = $request->query('teacher_id');
        $semester_id = $request->query('semester_id');

        if($teacher_id == null) {
            abort(404);
        }
        
        $current_school_session_id = $this->getSchoolCurrentSession();
        $semesters = $this->semesterRepository->getAll($current_school_session_id);
        $assignedTeacherRepository = new AssignedTeacherRepository();

        if($semester_id == null) {
            $courses = [];
        } else {
            $courses = $assignedTeacherRepository->getTeacherCourses($current_school_session_id, $teacher_id, $semester_id);
        }   
        $data = [
            'courses'=> $courses,
            'semesters'=> $semesters,
            'selected_semester_id' => $semester_id,
        ];
        return view('courses.teacher', $data);
    }
    /**
     * Show the form for creating a new resource.
     *
     * @return \Illuminate\Http\Response
     */
    /**
     * Store a newly created resource in storage.
     *
     * @param  TeacherAssignRequest  $request
     * @return \Illuminate\Http\Response
     */
    public function store(TeacherAssignRequest $request)
    {
        try {
            $assignedTeacherRepository = new AssignedTeacherRepository();
            $assignedTeacherRepository->assign($request->validated());

            return back()->with('status', 'Assigning teacher was successful!');
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
    }

    public function showAssignedTeachers(Request $request)
    {
        $position = $request->query('position'); // teacher_level
        $current_school_session_id = $this->getSchoolCurrentSession();
        $assignedTeacherRepository = new AssignedTeacherRepository();
        $assignedTeachers = $assignedTeacherRepository->getAssignedTeachersList($current_school_session_id, $position);
        $positions = User::where('role', 'teacher')->where('teacher_level', '!=', 'ကျောင်းဝန်ထမ်း')->distinct()->pluck('teacher_level');
        $data=[
            'assigned_teachers' => $assignedTeachers,
            'positions' => $positions,
            'selected_position' => $position
        ];
        return view('teachers.teacherAssignedList', $data);
    }

    //Edit Assign Teacher
    public function editAssignedTeacher($id)
    {
        $assignment = AssignedTeacher::with(['teacher', 'schoolClass', 'courses'])->findOrFail($id);
        $teachers = User::where('role', 'teacher')->get();
        $current_school_session_id = $this->getSchoolCurrentSession();
        $classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);
        $courses = Course::all();
        $data=[
            'assignment' => $assignment,
            'teachers' => $teachers,
            'classes' => $classes,
            'courses' => $courses
        ];
        return view('teachers.editAssignedTeacher', $data);
    }

    public function updateAssignedTeacher(Request $request, $id)
    {
        $validated = $request->validate([
            'teacher_id' => 'required|exists:users,id',
            'class_id' => 'required|exists:school_classes,id',
            'course_id' => 'required|exists:courses,id',
            'is_main_on_class_subject' => 'required|boolean',
        ]);
        try {
            $assignedTeacherRepository = new AssignedTeacherRepository();
            $assignedTeacherRepository->update($id, $validated);
            return redirect()->route('assigned.teachers.index')->with('status', 'Assignment updated successfully!');
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
    }

    public function destroy($id)
    {
        try {
            $assigned = AssignedTeacher::findOrFail($id);
            $assigned->delete();

            return redirect()->back()->with('status', 'Assignment deleted successfully.');
        } catch (\Exception $e) {
            return back()->withError('Failed to delete assignment: ' . $e->getMessage());
        }
    }
    
    // Create Assign Teacher
    public function create()
    {
        $current_school_session_id = $this->getSchoolCurrentSession();
        $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);
        $teachers = $this->userRepository->getAllTeachers();
        $courses = $this->courseRepository->getAll($current_school_session_id);
        $semesters = $this->semesterRepository->getAll($current_school_session_id);
        $data = [
            'current_school_session_id' => $current_school_session_id,
            'school_classes'            => $school_classes,
            'teachers'                  => $teachers,
            'courses'                   => $courses,
            'semesters'                 => $semesters
        ];
        return view('teachers.teacherAssignedCreate', $data);
    }
}
