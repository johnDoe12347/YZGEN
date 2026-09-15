<?php

namespace App\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\Request;
use App\Traits\SchoolSession;
use App\Interfaces\UserInterface;
use App\Interfaces\SectionInterface;
use App\Interfaces\SchoolClassInterface;
use App\Repositories\PromotionRepository;
use App\Http\Requests\StudentStoreRequest;
use App\Http\Requests\TeacherStoreRequest;
use App\Interfaces\SchoolSessionInterface;
use App\Repositories\StudentParentInfoRepository;
use App\Repositories\StudentAcademicInfoRepository;
use App\Imports\StudentsImport;
use Maatwebsite\Excel\Facades\Excel;
use App\Models\City;
use App\Models\Role;
use Illuminate\Support\Facades\DB;
use App\Models\Township;
use App\Models\Distinct;
use App\Models\RegionState;
use App\Models\User;
use Illuminate\Support\Facades\Hash;

class UserController extends Controller
{
    use SchoolSession;
    protected $userRepository;
    protected $schoolSessionRepository;
    protected $schoolClassRepository;
    protected $schoolSectionRepository;

    public function __construct(UserInterface $userRepository, SchoolSessionInterface $schoolSessionRepository, SchoolClassInterface $schoolClassRepository, SectionInterface $schoolSectionRepository)
    {
        // $this->middleware(['can:view users']);
        $this->userRepository = $userRepository;
        $this->schoolSessionRepository = $schoolSessionRepository;
        $this->schoolClassRepository = $schoolClassRepository;
        $this->schoolSectionRepository = $schoolSectionRepository;
    }

    /**
     * Store a newly created resource in storage.
     *
     * @param  TeacherStoreRequest $request
     * @return \Illuminate\Http\Response
     */
    public function storeTeacher(TeacherStoreRequest $request)
    {
        try {
            $this->userRepository->createTeacher($request->validated());
            return back()->with('status', 'Teacher creation was successful!');
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
    }

    public function getStudentList(Request $request)
    {
        $current_school_session_id = $this->getSchoolCurrentSession();
        $class_id = $request->query('class_id', 0);
        $search = $request->query('search');
        try {
            $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);
            $studentList = $this->userRepository->getAllStudents($current_school_session_id, $class_id, $search);
            $data = [
                'studentList' => $studentList,
                'school_classes' => $school_classes,
            ];
            return view('students.list', $data);
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
    }

    public function getSections(Request $request)
    {
        $class_id = $request->query('class_id');
        if (!$class_id) {
            return response()->json(['error' => 'Class ID is required'], 400);
        }
        try {
            // Assuming you have a Section model with a 'class_id' foreign key
            $sections = \App\Models\Section::where('class_id', $class_id)->get(['id', 'section_name']);
            return response()->json($sections);
        } catch (\Exception $e) {
            return response()->json(['error' => 'Failed to get sections'], 500);
        }
    }
    public function showStudentProfile($id)
    {
        $student = $this->userRepository->findStudent($id);
        $current_school_session_id = $this->getSchoolCurrentSession();
        $promotionRepository = new PromotionRepository();
        $promotion_info = $promotionRepository->getPromotionInfoById($current_school_session_id, $id);
        $data = [
            'student'           => $student,
            'promotion_info'    => $promotion_info,
        ];
        return view('students.profile', $data);
    }

    public function showTeacherProfile($id)
    {
        $current_school_session_id = $this->getSchoolCurrentSession();
        $teacher = $this->userRepository->findTeacher($id);
        $assignedTeacherRepository = new \App\Repositories\AssignedTeacherRepository();
        $assignments = $assignedTeacherRepository->getTeacherAssignments($current_school_session_id, $id);
        $data = [
            'teacher' => $teacher,
            'assignments' => $assignments,
            'current_session_id' => $current_school_session_id,
        ];
        return view('teachers.profile', $data);
    }

    public function destroyStudent($id)
    {
        try {
            $this->userRepository->deleteStudent($id);
            return back()->with('status', 'Student deleted successfully!');
        } catch (\Exception $e) {
            \Log::error("Error deleting student: " . $e->getMessage());
            // Return a user-friendly error message
            return back()->with('error', "We can't delete this record because it is being used by another program.");
        }
    }
    // public function destroyAllStudents()
    // {
    //     try {
    //         $this->userRepository->deleteAllStudents();
    //         return back()->with('status', 'Student deleted successfully!');
    //     } catch (\Exception $e) {
    //         \Log::error("Error deleting student: " . $e->getMessage());
    //         // Return a user-friendly error message
    //         return back()->with('error', "We can't delete this record because it is being used by another program.");
    //     }
    // }
    public function destroyAllStudents(Request $request)
    {
        try {
            $studentIds = $request->input('student_ids'); // may be null

            $this->userRepository->deleteAllStudents($studentIds);

            return back()->with('success', 'Student(s) deleted successfully!');
        } catch (\Exception $e) {
            \Log::error($e->getMessage());

            return back()->with(
                'error',
                "We can't delete this record because it is being used by another program."
            );
        }
    }


    public function deleteSelected(Request $request)
    {
        $ids = $request->input('ids', []);

        if (empty($ids)) {
            return back()->with('error', 'No students selected.');
        }

        try {
            DB::transaction(function () use ($ids) {
                foreach ($ids as $id) {
                    $this->userRepository->deleteStudent($id);
                }
            });

            return back()->with('success', 'Selected students deleted successfully!');
        } catch (\Exception $e) {
            \Log::error("Error deleting selected students: " . $e->getMessage());

            return back()->with('error', "Some students couldn't be deleted because they are used elsewhere.");
        }
    }


    public function createTeacher()
    {
        $cities = City::all();
        $roles = Role::all();
        $data = [
            'roles' => $roles,
            'cities' => $cities,
        ];
        return view('teachers.add', $data);
    }

    public function createStudent()
    {
        $current_school_session_id = $this->getSchoolCurrentSession();
        $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);
        $cities = City::all();
        $data = [
            'current_school_session_id' => $current_school_session_id,
            'school_classes'            => $school_classes,
            'cities'                   => $cities,
        ];
        return view('students.add', $data);
    }

    public function getTownshipsByCity(Request $request)
    {
        $city_id = $request->query('city_id');
        if (!$city_id) {
            return response()->json(['error' => 'City ID is required'], 400);
        }
        try {
            $city = City::with('townships')->findOrFail($city_id);
            return response()->json($city->townships);
        } catch (\Exception $e) {
            return response()->json(['error' => 'Failed to get townships'], 500);
        }
    }
    /**
     * Store a newly created resource in storage.
     *
     * @param  StudentStoreRequest $request
     * @return \Illuminate\Http\Response
     */
    public function storeStudent(StudentStoreRequest $request)
    {
        try {
            $this->userRepository->createStudent($request->validated());
            return back()->with('status', 'Student creation was successful!');
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
    }

    public function editStudent($student_id)
    {
        $current_school_session_id = $this->getSchoolCurrentSession();
        $student = $this->userRepository->findStudent($student_id);
        $studentParentInfoRepository = new StudentParentInfoRepository();
        $parent_info = $studentParentInfoRepository->getParentInfo($student_id);
        $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);
        $promotionRepository = new PromotionRepository();
        $promotion_info = $promotionRepository->getPromotionInfoById($current_school_session_id, $student_id);
        $studentAcademicInfoRepository = new StudentAcademicInfoRepository();
        $academic_info = $studentAcademicInfoRepository->getAcademicInfo($student_id);
        $cities = City::with('townships')->get();
        $selectedCity = $student->city;
        $selectedTownship = $student->township;
        // 🔽 Add this block for edit support
        $selectedClass = null;
        $selectedSection = null;
        $selectedDistinct = $student->distinct_geo ?? null;
        $selectedDivision = $student->division ?? null;
        $selectedBloodType = $student->blood_type ?? null;

        if ($promotion_info && $promotion_info->class_id) {
            $selectedClass = \App\Models\SchoolClass::with('sections')->find($promotion_info->class_id);
            $selectedSection = $selectedClass?->sections->firstWhere('id', $promotion_info->section_id);
        }

        return view('students.edit', [
            'student'           => $student,
            'parent_info'       => $parent_info,
            'promotion_info'    => $promotion_info,
            'academic_info'    => $academic_info,
            'school_classes'    => $school_classes,
            'cities'            => $cities,
            'selectedCity'      => $selectedCity,
            'selectedTownship'  => $selectedTownship,
            'selectedClass'     => $selectedClass,
            'selectedSection'   => $selectedSection,
            'selectedDistinct'   => $selectedDistinct,
            'selectedDivision'   => $selectedDivision,
            'selectedBloodType' => $selectedBloodType,
        ]);
    }

    public function updateStudent(Request $request)
    {
        try {
            $this->userRepository->updateStudent($request->toArray());
            return back()->with('status', 'Student update was successful!');
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
    }

    public function editTeacher($teacher_id)
    {
        $teacher = $this->userRepository->findTeacher($teacher_id);
        $cities = City::with('townships')->get();
        $selectedCity = $teacher->city;
        $selectedTownship = $teacher->township;
        $roles = Role::all();
        $data = [
            'teacher'   => $teacher,
            'cities' => $cities,
            'selectedCity' => $selectedCity,
            'selectedTownship' => $selectedTownship,
            'roles' => $roles
        ];
        return view('teachers.edit', $data);
    }
    public function updateTeacher(Request $request)
    {
        try {
            $this->userRepository->updateTeacher($request->toArray());
            return back()->with('status', 'Teacher update was successful!');
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
    }

    public function getTeacherList(Request $request)
    {
        $position = $request->query('teacher_level');
        $current_school_session_id = $this->getSchoolCurrentSession();
        $positions = [
            'Founder',
            'ကျောင်းအုပ်ကြီး',
            'မူလတန်းပြ',
            'အလယ်တန်း​ပြ',
            'အထက်တန်းပြ',
            'ကွန်ပြူတာဆရာ',
            'ကျောင်းဝန်ထမ်း',
        ];
        // $id = $request->query('id', 0);
        //get the teacher list based on the id 
        $query = $this->userRepository->getTeacherQuery();
        // if (!empty($id)) {
        //     $query = $query->where('id', $id);
        // }
        if ($position == 't') {
            $query = $query->where('teacher_level', '<>', 'ကျောင်းဝန်ထမ်း');
        } elseif ($position == 's') {
            $query = $query->where('teacher_level', '=', 'ကျောင်းဝန်ထမ်း');
        }
        // Apply either search or position filter (not both)
        if ($request->filled('search')) {
            $query->where(function ($q) use ($request) {
                $q->where('first_name', 'like', '%' . $request->search . '%')
                    ->orWhere('last_name', 'like', '%' . $request->search . '%')
                    ->orWhere('trc', 'like', '%' . $request->search . '%');
            });
        } elseif ($request->filled('position')) {
            $query->where('teacher_level', $request->position);
        }
        $teachers = $query->paginate(10);
        $assignedTeacherRepository = new \App\Repositories\AssignedTeacherRepository();
        $assignments = $assignedTeacherRepository->getAllAssignments($current_school_session_id);
        $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);
        $data = [
            'positions' => $positions,
            'teachers' => $teachers,
            'assignments' => $assignments,
            'school_classes' => $school_classes,
            'current_session_id' => $current_school_session_id,
        ];
        if ($request->ajax()) {
            return view('teachers.partials.table', $data)->render();
        }
        return view('teachers.list', $data);
    }
    public function destroyTeacher($id)
    {
        try {
            $this->userRepository->deleteTeacher($id);
            return back()->with('status', 'Teacher deleted successfully!');
        } catch (\Exception $e) {
            \Log::error("Error deleting teacher: " . $e->getMessage());
            return back()->with('error', "We can't delete this record because it is being used by another program.");
        }
    }


    // Student Data Migration
    public function studentDataMigration()
    {
        return view('studentDataMigration.studentdatamigration');
    }

    public function downloadStudentMigrationExcel()
    {
        $filePath = public_path('datamigration/student/student-data.xlsx');

        if (!file_exists($filePath)) {
            return back()->with('error', 'Excel file not found.');
        }

        return response()->download($filePath, 'student-data.xlsx');
    }

    public function importStudentData(Request $request)
    {
        $request->validate([
            'import_file' => 'required|mimes:xlsx,xls,csv',
        ]);

        $import = new StudentsImport();

        try {
            Excel::import($import, $request->file('import_file'));
            if ($import->hasError) {
                return back()->with([
                    'error' => 'Excel file contains validation errors.',
                    'excelErrors' => $import->errorMessage,
                ]);
            }
            return back()->with('success', 'Students imported successfully!');
        } catch (\Throwable $e) {
            return back()->with('error', 'Please check your file.');
        }
    }

    public function userList()
    {
        $users = User::with(['townships', 'distinct'])->paginate(10);

        return view('users.list', compact('users'));
    }

    public function createUser()
    {
        $roles = Role::all();
        $divisions = Distinct::all();
        $townships = Township::all();
        $regions = RegionState::all();

        return view('users.create', compact('roles', 'divisions', 'townships', 'regions'));
    }

    public function storeUser(Request $request)
    {
        $request->validate([
            'first_name' => 'required|string|max:255,regex:/^[A-Za-z]+$/',
            'email'      => 'required|email|unique:users,email',
            'username'   => ['required', 'string', 'max:255', 'unique:users,username', 'regex:/^[\x00-\x7F]+$/'],
            'role'       => 'required|string|max:255',
            'password'   => 'required|string|min:8|confirmed',
            'password_confirmation' => 'required|string|min:8|same:password',

            // Conditional validation
            'distinct_geo' => 'required_if:role,DistinctUserRole,TownshipUserRole',
            'township_id'  => 'required_if:role,TownshipUserRole',
            'division' => 'required_if:role,TownshipUserRole'
        ]);

        $this->userRepository->createUser($request->all());

        return redirect()->route('users.list')->with('success', 'User created successfully.');
    }
    public function destroyUser($id)
    {
        $user = User::findOrFail($id);

        $user->delete();
        return redirect()->route('users.list')->with('success', 'User deleted successfully.');
    }

    public function editUser($id)
    {
        $user = User::findOrFail($id);

        $divisions = Distinct::all();
        $roles = Role::all();
        $regions = RegionState::all();
        $townships = $user->distinct_geo
            ? Township::where('distinct_id', $user->distinct_geo)->get()
            : collect();

        return view('users.edit', compact('user', 'divisions', 'roles', 'townships', 'regions'));
    }

    public function updateUser(Request $request, $id)
    {
        $request->validate([
            'first_name' => 'required|string|max:255',
            'email'      => 'required|email|unique:users,email,' . $id,
            'username'   => 'required|string|max:255|unique:users,username,' . $id,
            'role'       => 'required|string|max:255',
            // Conditional validation
            'distinct_geo' => 'required_if:role,DistinctUserRole,TownshipUserRole',
            'township_id'  => 'required_if:role,TownshipUserRole',
            'division' => 'required_if:role,TownshipUserRole',
        ]);

        $this->userRepository->updateUser($id, $request->all());

        return redirect()->route('users.list')
            ->with('success', 'User updated successfully.');
    }

    public function editResetPassword($id)
    {
        $user = User::findOrFail($id);
        return view('users.resetpassword', compact('user'));
    }

    public function resetPassword(Request $request, $id)
    {
        $request->validate([
            'password' => 'required|string|min:8|confirmed',
        ]);

        $user = User::findOrFail($id);
        $user->password = Hash::make($request->password);
        $user->save();

        return redirect()->route('users.list')
            ->with('success', 'Password reset successfully.');
    }
}
