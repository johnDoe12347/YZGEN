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
use App\Interfaces\DistinctInterface;
use App\Interfaces\RegionStateInterface;
use App\Interfaces\TownshipInterface;
use App\Interfaces\CityInterface;
use App\Models\City;
use App\Models\Role;
use App\Imports\StudentsImport;
use App\Models\SchoolClass;
use App\Repositories\AssignedTeacherRepository;
use Maatwebsite\Excel\Facades\Excel;
use Carbon\Carbon;
use App\Models\User;
use Illuminate\Support\Facades\Hash;

class UserController extends Controller
{
    use SchoolSession;
    protected $userRepository;
    protected $schoolSessionRepository;
    protected $schoolClassRepository;
    protected $schoolSectionRepository;
    protected $distinctRepo;
    protected $regionRepo;
    protected $townshipRepo;
    protected $cityRepo;

    public function __construct(
        UserInterface $userRepository,
        SchoolSessionInterface $schoolSessionRepository,
        SchoolClassInterface $schoolClassRepository,
        SectionInterface $schoolSectionRepository,
        RegionStateInterface $regionRepo,
        DistinctInterface $distinctRepo,
        TownshipInterface $townshipRepo,
        CityInterface $cityRepo
    ) {
        // $this->middleware(['can:view users']);
        $this->userRepository = $userRepository;
        $this->schoolSessionRepository = $schoolSessionRepository;
        $this->schoolClassRepository = $schoolClassRepository;
        $this->schoolSectionRepository = $schoolSectionRepository;
        $this->regionRepo = $regionRepo;
        $this->townshipRepo = $townshipRepo;
        $this->cityRepo = $cityRepo;
        $this->distinctRepo = $distinctRepo;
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
            $data = $request->validated();
            if (!empty($data['joined_date'])) {
                $data['joined_date'] = \Carbon\Carbon::createFromFormat('d/m/Y', $data['joined_date'])->format('Y-m-d');
            }
            $this->userRepository->createTeacher($data);
            return back()->with('status', 'Teacher creation was successful!');
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
    }


    // ------ DON'T REMOVE THIS CAUSE WE MAY USE IT LATER -------
    // public function getStudentList(Request $request)
    // {
    //     $current_school_session_id = $this->getSchoolCurrentSession();
    //     $class_id = $request->query('class_id', 0);
    //     $search = $request->query('search');
    //     try {
    //         $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);
    //         $studentList = $this->userRepository->getAllStudents($current_school_session_id, $class_id, $search);
    //         // dd($studentList);
    //         $data = [
    //             'studentList' => $studentList,
    //             'school_classes' => $school_classes,
    //         ];
    //         return view('students.list', $data);
    //     } catch (\Exception $e) {
    //         return back()->withError($e->getMessage());
    //     }
    // }

    public function getStudentList(Request $request)
    {
        $user = auth()->user();
        $current_school_session_id = $this->getSchoolCurrentSession();
        // dd($current_school_session_id);
        $class_id = $request->query('class_id', 0);
        $search = $request->query('search');
        $stayHostel = $request->query('stay_hostel');
        $takeFerry = $request->query('take_ferry');
        $section_id = $request->query('section_id', 0);
        $is_inactive = $request->inactive_only ? 1 : null;
        try {
            if ($user->role === 'Teacher') {
                $school_classes = $this->schoolClassRepository->getClassesByTeacher($user->id, $current_school_session_id);
                $sectionByClass = $this->schoolSectionRepository->getAllByClassId($class_id);
                // $sections=$this->schoolSectionRepository->getSectionsByTeacher($user->id, $current_school_session_id);
                $studentList = $this->userRepository->getAllStudentsByTeacher($user->id, $current_school_session_id, $search, $class_id, $section_id);
            } else {
                // dd($user->role);
                $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);
                // dd($school_classes);
                $sectionByClass = $this->schoolSectionRepository->getAllByClassId($class_id);
                $studentList = $this->userRepository->getAllStudents($current_school_session_id, $class_id, $section_id, $stayHostel, $takeFerry, $search, $is_inactive);
                // dd($studentList);
            }
            // dd($studentList);
            $data = [
                'studentList'   => $studentList,
                'school_classes' => $school_classes,
                'sectionByClass' => $sectionByClass ?? [],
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
    public function createTeacher()
    {
        $role = auth()->user()->role; // Logged-in user
        $cities = City::all();
        $userRole = Role::where('name', $role)->first();
        if ($userRole && $userRole->is_system_admin == 1) {
            // System Admin → can see all roles
            $roles = Role::all();
        } else {
            // Non-admin → hide system admin role
            $roles = Role::where('is_system_admin', 0)->get();
        }
        $regions = $this->regionRepo->all();
        $distincts = $this->distinctRepo->all();
        $townships = $this->townshipRepo->all();
        $cities = $this->cityRepo->all();
        $data = [
            'roles' => $roles,
            'regions'                   => $regions,
            'distincts'                 => $distincts,
            'townships'                 => $townships,
            'cities'                   => $cities,
        ];
        return view('teachers.add', $data);
    }

    public function createStudent()
    {
        try {
            if ($this->userRepository->IsOverStudentRecordLimit()) {
                return back()->with('error', 'Student record count limitation reached. Cannot create more students.');
            }
            $current_school_session_id = $this->getSchoolCurrentSession();
            // $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);
            $school_classes = $this->schoolClassRepository->getClassesWithSections($current_school_session_id);
            $regions = $this->regionRepo->all();
            $distincts = $this->distinctRepo->all();
            $townships = $this->townshipRepo->all();
            $cities = $this->cityRepo->all();
            $data = [
                'current_school_session_id' => $current_school_session_id,
                'school_classes'            => $school_classes,
                'regions'                   => $regions,
                'distincts'                 => $distincts,
                'townships'                 => $townships,
                'cities'                   => $cities,
            ];
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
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
        // Format birthday to d-m-Y for UI
        $student->formatted_birthday = $student->birthday
            ? Carbon::parse($student->birthday)->format('d-m-Y')
            : null;
        $parent_info = (new StudentParentInfoRepository())->getParentInfo($student_id);
        // $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);
        $school_classes = $this->schoolClassRepository->getClassesWithSections($current_school_session_id);
        $promotion_info = (new PromotionRepository())->getPromotionInfoById($current_school_session_id, $student_id);
        $academic_info = (new StudentAcademicInfoRepository())->getAcademicInfo($student_id);
        $regions   = $this->regionRepo->all();
        $distincts = $this->distinctRepo->all();
        $townships = $this->townshipRepo->all();
        $cities    = $this->cityRepo->all();
        $selectClass = $academic_info ? $academic_info->school_class : null;
        $selectedCity       = $student->city_id;
        $selectedTownship   = $student->township_id;
        $selectedDistinct   = $student->distinct_id;
        $selectedRegion     = optional($student->division) ?? null;
        $selectedClass = null;
        $selectedSection = null;
        if ($promotion_info && $promotion_info->class_id) {
            $selectedClass = SchoolClass::with('sections')->find($promotion_info->class_id);
            $selectedSection = $selectedClass?->sections->firstWhere('id', $promotion_info->section_id);
        }
        return view('students.edit', [
            'student'        => $student,
            'parent_info'    => $parent_info,
            'promotion_info' => $promotion_info,
            'academic_info'  => $academic_info,
            'school_classes' => $school_classes,
            'selectedClass'  => $selectedClass,
            'selectedSection' => $selectedSection,
            // address data binding
            'regions'        => $regions,
            'distincts'      => $distincts,
            'townships'      => $townships,
            'cities'         => $cities,
            // selected address data binding
            'selectedRegion'    => $selectedRegion,
            'selectedDistinct'  => $selectedDistinct,
            'selectedTownship'  => $selectedTownship,
            'selectedCity'      => $selectedCity
        ]);
    }

    public function updateStudent(Request $request)
    {
        try {
            $this->userRepository->updateStudent($request->toArray());
            return redirect()->route('student.profile', $request->student_id)->with('status', 'Student update was successful!');
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
    }

    public function editTeacher($teacher_id)
    {
        // Logged-in user role
        $role = auth()->user()->role;
        //SAME ROLE LOGIC AS createTeacher()
        $userRole = Role::where('name', $role)->first();
        if ($userRole && $userRole->is_system_admin == 1) {
            // System Admin → can see all roles
            $roles = Role::all();
        } else {
            // Non-admin → hide system admin role
            $roles = Role::where('is_system_admin', 0)->get();
        }
        // Get teacher data
        $teacher = $this->userRepository->findTeacher($teacher_id);
        $regions   = $this->regionRepo->all();
        $distincts = $this->distinctRepo->all();
        $townships = $this->townshipRepo->all();
        $cities    = $this->cityRepo->all();
        $selectedCity       = $teacher->city_id;
        $selectedTownship   = $teacher->township_id;
        $selectedDistinct   = $teacher->distinct_id;
        $selectedRegion     = $teacher->division;
        $data = [
            'teacher'   => $teacher,
            'regions'        => $regions,
            'distincts'      => $distincts,
            'townships'      => $townships,
            'cities'         => $cities,
            'selectedRegion'    => $selectedRegion,
            'selectedDistinct'  => $selectedDistinct,
            'selectedTownship'  => $selectedTownship,
            'selectedCity'      => $selectedCity,
            'roles' => $roles
        ];
        return view('teachers.edit', $data);
    }

    public function updateTeacher(Request $request)
    {
        try {
            $data = $request->all();
            if (!empty($data['joined_date'])) {
                $data['joined_date'] = \Carbon\Carbon::createFromFormat('d/m/Y', $data['joined_date'])->format('Y-m-d');
            }
            $this->userRepository->updateTeacher($data);
            return redirect()
                ->route('teacher.profile', $request->teacher_id)
                ->with('status', 'Teacher update was successful!');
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
        $assignedTeacherRepository = new AssignedTeacherRepository();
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
        try {
            if ($this->userRepository->IsOverStudentRecordLimit()) {
                return back()->with('error', 'Student record count limitation reached. Cannot import more students.');
            }
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
        return view('studentDataMigration.studentdatamigration');
    }

    public function downloadStudentMigrationExcel()
    {

        try {
            if ($this->userRepository->IsOverStudentRecordLimit()) {
                return back()->with('error', 'Student record count limitation reached. Cannot download template.');
            }
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }

        $filePath = public_path('datamigration/student/student-data.xlsx');

        if (!file_exists($filePath)) {
            return back()->with('error', 'Excel file not found.');
        }

        return response()->download($filePath, 'student-data.xlsx');
    }

    public function importStudentData(Request $request)
    {
        $request->validate([
            'import_file' => 'required|mimes:xlsx,xls,csv'
        ]);

        $import = new StudentsImport();

        try {

            Excel::import($import, $request->file('import_file'));

            if ($import->hasError) {
                return back()->with('import_errors', $import->errors);
            }

            return back()->with('success', 'Students imported successfully!');
        } catch (\Exception $e) {

            return back()->with('error', $e->getMessage());
        }
    }

    public function createStudentInactive(Request $request, $student_id)
    {
        $request->validate([
            'reason' => 'required|string|max:255',
            'is_inactive_date' => 'nullable|date_format:d/m/Y',
        ]);
        $inactiveDate = null;
        if ($request->filled('is_inactive_date')) {
            try {
                $inactiveDate = \Carbon\Carbon::createFromFormat('d/m/Y', $request->is_inactive_date)->format('Y-m-d');
            } catch (\Exception $e) {
                $inactiveDate = null;
            }
        }
        $this->userRepository->inactiveStudent($student_id, [
            'is_inactive' => 1,
            'reason' => $request->reason,
            'is_inactive_date' => $inactiveDate,
        ]);
        return redirect()->back()->with('status', __('localizationkeys.StudentInactivatedSuccessfully'));
    }

    public function userList()
    {
        $currentUser = auth()->user();

        // Get the logged-in user's role
        $userRole = Role::where('name', $currentUser->role)->first();

        if ($userRole && $userRole->is_system_admin == 1) {
            // SystemAdmin → can see SystemAdmin, Admin, Staff
            $users = User::whereIn('role', ['SysAdmin', 'Admin', 'Staff'])->paginate(10);
        } else {
            // Non-system-admin → only Admin and Staff
            $users = User::whereIn('role', ['Admin', 'Staff'])->paginate(10);
        }

        return view('users.list', compact('users'));
    }

    public function createUser()
    {
        $currentUser = auth()->user();

        // Get the logged-in user's role details from your Role table
        $userRole = \App\Models\Role::where('name', $currentUser->role)->first();

        if ($userRole && $userRole->is_system_admin == 1) {
            // SystemAdmin → can assign all roles
            $roles = \App\Models\Role::whereIn('name', ['SysAdmin', 'Admin', 'Staff'])->get();
        } else {
            // Admin/Staff → can assign only Admin and Staff
            $roles = \App\Models\Role::whereIn('name', ['Admin', 'Staff'])->get();
        }

        return view('users.create', compact('roles'));
    }

    public function storeUser(Request $request)
    {
        $request->validate([
            'first_name' => ['required', 'string', 'max:255', 'regex:/^[A-Za-z]+$/'],
            'email'      => ['required', 'email', 'unique:users,email'],
            'username'   => ['required', 'string', 'max:255', 'unique:users,username', 'regex:/^[\x00-\x7F]+$/'],
            'role'       => ['required', 'in:Admin,Staff,SysAdmin'],
            'password'   => ['required', 'string', 'min:8', 'confirmed'],
        ], [
            // ✅ CUSTOM MESSAGES (like your screenshot)
            'first_name.required' => 'The name field is required.',
            'first_name.regex'    => 'Only letters are allowed in name.',

            'email.required' => 'The email field is required.',
            'email.email'    => 'Please enter a valid email address.',
            'email.unique'   => 'This email is already taken.',

            'username.required' => 'The username field is required.',
            'username.unique'   => 'This username already exists.',
            'username.regex'    => 'Username must be ASCII characters only.',

            'role.required' => 'Please select a role.',

            'password.required'  => 'The password field is required.',
            'password.min'       => 'Password must be at least 8 characters.',
            'password.confirmed' => 'Password confirmation does not match.',
        ]);

        $this->userRepository->createUser($request->all());

        return redirect()->route('users.list')
            ->with('success', 'User created successfully.');
    }

    public function destroyUser($id)
    {
        $user = User::findOrFail($id);

        $user->delete();
        return redirect()->route('users.list')->with('success', 'User deleted successfully.');
    }

    public function editUser($id)
    {
        $user = \App\Models\User::findOrFail($id);

        $currentUser = auth()->user();

        // Get logged-in user's role info
        $userRole = \App\Models\Role::where('name', $currentUser->role)->first();

        if ($userRole && $userRole->is_system_admin == 1) {
            // SystemAdmin → can see all roles
            $roles = \App\Models\Role::whereIn('name', ['SysAdmin', 'Admin', 'Staff'])->get();
        } else {
            // Admin/Staff → only Admin and Staff
            $roles = \App\Models\Role::where('is_system_admin', 0)
                ->whereIn('name', ['Admin', 'Staff'])
                ->get();
        }

        return view('users.edit', compact('user', 'roles'));
    }

    public function updateUser(Request $request, $id)
    {
        $request->validate([
            'first_name' => 'required|string|max:255',
            'email'      => 'required|email|unique:users,email,' . $id,
            'username'   => 'required|string|max:255|unique:users,username,' . $id,
            'role'       => 'required|in:Admin,Staff,SysAdmin',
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
            'password' => 'required|string|min:8',
            'password_confirmation' => 'required|same:password',
        ], [
            'password_confirmation.same' => 'Confirm password does not match.',
        ]);

        $user = User::findOrFail($id);
        $user->password = Hash::make($request->password);
        $user->save();

        return redirect()->route('users.list')
            ->with('success', 'Password reset successfully.');
    }
}
