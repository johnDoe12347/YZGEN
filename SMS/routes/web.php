<?php

use App\Http\Controllers\AcademicSettingController;
use App\Http\Controllers\AdminDashboardController;
use App\Http\Controllers\StudentAttendanceController;
use Illuminate\Support\Facades\Route;
use App\Http\Controllers\AuthController;
use App\Http\Controllers\AssignedTeacherController;
use App\Http\Controllers\AssignmentController;
use App\Http\Controllers\AttendanceController;
use App\Http\Controllers\CourseController;
use App\Http\Controllers\EventController;
use App\Http\Controllers\ExamRuleController;
use App\Http\Controllers\GradeRuleController;
use App\Http\Controllers\GradingSystemController;
use App\Http\Controllers\SchoolClassController;
use App\Http\Controllers\SchoolSessionController;
use App\Http\Controllers\SectionController;
use App\Http\Controllers\SemesterController;
use App\Http\Controllers\ExamController;
use App\Http\Controllers\NoticeController;
use App\Http\Controllers\RoutineController;
use App\Http\Controllers\PromotionController;
use App\Http\Controllers\MarkController;
use App\Http\Controllers\SyllabusController;
use App\Http\Controllers\UserController;
use App\Http\Controllers\CityController;
use App\Http\Controllers\ClassOwnerTeacherDashboardController;
use App\Http\Controllers\DailyCprController;
use App\Http\Controllers\ExportCprController;
use App\Http\Controllers\LocaleController;
use App\Http\Controllers\MenuPermissionController;
use App\Http\Controllers\MonthlyCprController;
use App\Http\Controllers\PersonalTypeController;
use App\Http\Controllers\QuarlyCprController;
use App\Http\Controllers\RoomAssetController;
use App\Http\Controllers\TownshipController;
use App\Http\Controllers\SchoolFeesPaymentController;
use App\Http\Controllers\StaffAttendanceController;
use App\Http\Controllers\TeacherFeesPaymentController;
use App\Http\Controllers\RegionStateController;
use App\Http\Controllers\SchoolLocationController;
use App\Http\Controllers\DistinctController;
use App\Http\Controllers\RoleController;
use App\Http\Controllers\StudentDashboardController;
use App\Http\Controllers\SubjectTeacherDashboardController;
use App\Http\Controllers\HolidayController;
use App\Http\Controllers\GradingRuleController;
use App\Http\Controllers\SchoolAssetController;
use App\Http\Controllers\MessageBoxController;
use App\Http\Controllers\LeaveRequestController;
use App\Http\Controllers\ExpenseController;
use App\Http\Controllers\ExpenseTypeController;

//temepory remove for home page (request from Ko Jane (oct,13,2025))
// Route::get('/', function () {
//     return view('homepage');
// })->name('homepage');
// Route::get('/', function () {
//     return view('login');
// })->name('login');
Route::get('/', function () {
    if (auth()->check()) {
        $user = auth()->user();
        if ($user->role == 'Admin' || $user->role == 'SysAdmin') {
            return redirect()->route('admin-dashboard');
        } elseif ($user->role == 'Student') {
            return redirect()->route('student-dashboard');
        } elseif ($user->role == 'Teacher') {
            $sessionId = session('current_school_session_id');
            $isClassOwner = app('App\Interfaces\AssignedTeacherInterface')->checkClassOwnerTeacher($sessionId, $user->id);
            if ($isClassOwner) {
                return redirect()->route('class-owner-teacher-dashboard');
            } else {
                return redirect()->route('subject-teacher-dashboard');
            }
        }
    } else {
        return redirect()->route('login');
    }
});


Route::get('locale/{lang}', [LocaleController::class, 'setLocale'])->name('locale.set');
Route::middleware(['guest', 'localization'])->group(function () {
    Route::get('/login', [AuthController::class, 'login'])->name('login');
    Route::post('/login', [AuthController::class, 'process'])->name('login.process');
});

Route::middleware(['auth', 'localization'])->group(function () {
    // Admin and SysAdmin Routes Access Only
    Route::middleware(['auth', 'role:Admin,SysAdmin'])->group(function () {
        Route::get('/admin-dashboard', [AdminDashboardController::class, 'index'])->name('admin-dashboard');
        Route::get('/students/{id}/reset-password', [AuthController::class, 'editStudentPassword'])->name('student.password.edit');
        Route::post('/students/{id}/reset-password', [AuthController::class, 'updateStudentPassword'])->name('student.password.update');
        //Academic Setting
        Route::get('/academics/settings', [AcademicSettingController::class, 'index'])->name('academic.setting');
        Route::post('attandence/update', [AcademicSettingController::class, 'updateAttendanceType'])->name('attatndence.update');
        Route::post('final-marks-submission-status/update', [AcademicSettingController::class, 'updateFinalMarksSubmissionStatus'])->name('final.marks.submission.status.update');
        Route::get('academics/view', [AcademicSettingController::class, 'viewAcademicPeriod'])->name('academics.view');
        Route::get('/academics/{id}/edit', [AcademicSettingController::class, 'edit'])->name('academic.edit');
        Route::put('/academics/{id}', [AcademicSettingController::class, 'update'])->name('academic.update.submit');
        //Session
        Route::post('session/store', [SchoolSessionController::class, 'store'])->name('session.store');
        Route::post('session/browse', [SchoolSessionController::class, 'browse'])->name('session.browse');
        //Semester
        Route::post('semester/store', [SemesterController::class, 'store'])->name('semester.store');
        //Class
        Route::get('/classes', [SchoolClassController::class, 'index'])->name('class.list');
        Route::post('class/store', [SchoolClassController::class, 'store'])->name('class.store');
        Route::get('/class/edit/{id}', [SchoolClassController::class, 'edit'])->name('class.edit');
        Route::post('class/update', [SchoolClassController::class, 'update'])->name('class.update');
        //Section
        Route::post('section/create', [SectionController::class, 'store'])->name('section.create');
        Route::post('section/store', [SectionController::class, 'store'])->name('section.store');
        Route::get('/section/edit/{id}', [SectionController::class, 'edit'])->name('section.edit');
        Route::post('section/update', [SectionController::class, 'update'])->name('section.update');
        Route::get('/section', [SectionController::class, 'getByClassId'])->name('get.sections.courses.by.classId');
        Route::get('/sections-courses-teachers', [SectionController::class, 'getSectionsCoursesTeachersByClassId'])->name('get.sections.courses.teachers.by.classId');
        // Courses
        Route::post('course/store', [CourseController::class, 'store'])->name('course.store');
        Route::post('course/update', [CourseController::class, 'update'])->name('course.update');
        Route::get('course/edit/{id}', [CourseController::class, 'edit'])->name('course.edit');
        Route::delete('course/{course}', [CourseController::class, 'destroy'])->name('course.destroy');
        //teacher
        Route::get('teacher/add', [AcademicSettingController::class, 'create'])->name('teacher.create');
        Route::get('/teacher/add', [UserController::class, 'createTeacher'])->name('teacher.create');
        Route::post('teacher/store', [UserController::class, 'storeTeacher'])->name('teacher.store');
        Route::post('teacher/assign', [AssignedTeacherController::class, 'store'])->name('teacher.assign');
        Route::get('/teachers', [UserController::class, 'getTeacherList'])->name('teacher.list');
        Route::get('teacher/profile/{id}', [UserController::class, 'showTeacherProfile'])->name('teacher.profile');
        Route::get('/teachers/edit/{id}', [UserController::class, 'editTeacher'])->name('teacher.edit');
        Route::post('teacher/update', [UserController::class, 'updateTeacher'])->name('teacher.update');
        Route::delete('/teachers/{id}', [UserController::class, 'destroyTeacher'])->name('teacher.destroy');
        Route::post('/students/{student_id}/inactive', [UserController::class, 'createStudentInactive'])->name('student.inactive');
        //notice
        Route::get('/notice/create', [NoticeController::class, 'create'])->name('notice.create');
        Route::post('/notice/store', [NoticeController::class, 'store'])->name('notice.store');
        Route::get('/notice/{id}/edit', [NoticeController::class, 'edit'])->name('notice.edit');
        Route::delete('/notice/{notice}', [NoticeController::class, 'destroy'])->name('notice.destroy');
        Route::put('/notice/{notice}', [NoticeController::class, 'update'])->name('notice.update');
        // Calendar events
        Route::get('calendar-event', [EventController::class, 'index'])->name('events.list');
        Route::post('calendar-crud-ajax', [EventController::class, 'calendarEvents'])->name('events.crud');
        //syllabus
        Route::get('/syllabuses', [SyllabusController::class, 'index'])->name('syllabus.list');
        Route::get('/syllabus/add', [SyllabusController::class, 'create'])->name('syllabus.create');
        Route::post('/syllabus/store', [SyllabusController::class, 'store'])->name('syllabus.store');
        Route::get('/syllabus/{syllabus}/edit', [SyllabusController::class, 'edit'])->name('syllabus.edit');
        Route::put('/syllabus/{syllabus}', [SyllabusController::class, 'update'])->name('syllabus.update');
        // Routines
        Route::get('/routine', [RoutineController::class, 'index'])->name('routine');
        Route::get('/routine/add', [RoutineController::class, 'create'])->name('routine.create');
        Route::post('/routine/store', [RoutineController::class, 'store'])->name('routine.store');
        Route::get('/routine/list', [RoutineController::class, 'list'])->name('routine.list');
        Route::get('/routine/view', [RoutineController::class, 'view'])->name('routine.view');
        Route::get('/routine/listbyClassId', [RoutineController::class, 'listbyClassId'])->name('routine.listbyClassId');
        Route::get('/routine/{id}/edit', [RoutineController::class, 'edit'])->name('routine.edit');
        Route::put('/routine/{id}/update', [RoutineController::class, 'update'])->name('routine.update');
        Route::delete('/routine/{id}/destroy', [RoutineController::class, 'destroy'])->name('routine.destroy');
        //Promotion
        Route::get('/promotions', [PromotionController::class, 'index'])->name('promotions.list');
        Route::get('/promotions/promote', [PromotionController::class, 'create'])->name('promotions.create');
        Route::post('/promotions/promote', [PromotionController::class, 'store'])->name('promotions.store');
        // City master setup
        Route::get('/cities', [CityController::class, 'index'])->name('cities.index');
        Route::get('/cities/create', [CityController::class, 'create'])->name('cities.create');
        Route::post('/cities', [CityController::class, 'store'])->name('cities.store');
        Route::get('/cities/{id}/edit', [CityController::class, 'edit'])->name('cities.edit');
        Route::put('/cities/{id}', [CityController::class, 'update'])->name('cities.update');
        Route::delete('/cities/{id}', [CityController::class, 'destroy'])->name('cities.destroy');
        Route::get('/cities-by-township/{id}', [CityController::class, 'getByTownship']);
        // Township master setup
        Route::get('/townships', [TownshipController::class, 'index'])->name('townships.index');
        Route::get('/townships/create', [TownshipController::class, 'create'])->name('townships.create');
        Route::post('/townships', [TownshipController::class, 'store'])->name('townships.store');
        Route::get('/townships/{id}/edit', [TownshipController::class, 'edit'])->name('townships.edit');
        Route::put('/townships/{id}/update', [TownshipController::class, 'update'])->name('townships.update');
        Route::delete('/townships/{id}', [TownshipController::class, 'destroy'])->name('townships.destroy');
        Route::get('/townships-by-city', [UserController::class, 'getTownshipsByCity'])->name('townships.by.city');
        Route::get('/townships-by-distinct/{id}', [TownshipController::class, 'getByDistinct']);
        // School Fees Payment  
        Route::get('schoolfeespayment/create', [SchoolFeesPaymentController::class, 'create'])->name('schoolfeespayment.create');
        Route::post('schoolfeespayment/store', [SchoolFeesPaymentController::class, 'store'])->name('schoolfeespayment.store');
        Route::get('schoolfeespayment/{id}/edit', [SchoolFeesPaymentController::class, 'edit'])->name('schoolfeespayment.edit');
        Route::put('schoolfeespayment/{id}', [SchoolFeesPaymentController::class, 'update'])->name('schoolfeespayment.update');
        Route::delete('schoolfeespayment/{id}', [SchoolFeesPaymentController::class, 'destroy'])->name('schoolfeespayment.destroy');
        Route::get('/getstudentsbyclassId/{class_id}', [SchoolFeesPaymentController::class, 'getStudentsByClass']);
        Route::get('/unpaidstudents', [SchoolFeesPaymentController::class, 'unpaidStudents'])->name('schoolfeespayment.unpaid');
        // Fetch fees for a selected student
        Route::get('/getStudentFees/{student}', [SchoolFeesPaymentController::class, 'getStudentFees']);

        // Room Asset routes
        Route::get('/roomassets/create', [RoomAssetController::class, 'create'])->name('roomassets.create');
        Route::get('/roomassets', [RoomAssetController::class, 'index'])->name('roomassets.index');
        Route::get('/roomassets/{id}', [RoomAssetController::class, 'show'])->name('roomassets.show');
        Route::post('/roomassets', [RoomAssetController::class, 'store'])->name('roomassets.store');
        Route::put('/roomassets/{id}', [RoomAssetController::class, 'update'])->name('roomassets.update');
        Route::delete('/roomassets/{id}', [RoomAssetController::class, 'destroy'])->name('roomassets.destroy');
        Route::get('/roomassets', [RoomAssetController::class, 'listHeaders'])->name('roomassets.list');
        Route::get('/roomassets/{id}', [RoomAssetController::class, 'show'])->name('roomassets.show');
        Route::delete('/roomassets/{id}', [RoomAssetController::class, 'destroy'])->name('roomassets.destroy');
        Route::get('/roomassets/{id}/edit', [RoomAssetController::class, 'edit'])->name('roomassets.edit');
        Route::put('/roomassets/{id}', [RoomAssetController::class, 'update'])->name('roomassets.update');
        Route::get('/roomassets/{id}/edit', [RoomAssetController::class, 'edit'])->name('roomassets.edit');
        Route::put('/roomassets/{id}', [RoomAssetController::class, 'update'])->name('roomassets.update');
        Route::get('/roomassets/item/{id}/edit', [RoomAssetController::class, 'editItem'])->name('roomassets.itemEdit');
        Route::put('/roomassets/item/{id}', [RoomAssetController::class, 'updateItem'])->name('roomassets.itemUpdate');
        Route::delete('/roomassets/item/{id}', [RoomAssetController::class, 'destroyItem'])->name('roomassets.itemDestroy');
        Route::get('/assets-report', [RoomAssetController::class, 'assetReport'])->name('assetsreport.index');
        Route::get('/assets-report/export', [RoomAssetController::class, 'exportAssetReport'])->name('assetsreport.export');
        // School Asset routes
        Route::get('/schoolassets', [SchoolAssetController::class, 'index'])->name('schoolassets.index');
        Route::get('/schoolassets/create', [SchoolAssetController::class, 'create'])->name('schoolassets.create');
        Route::post('/schoolassets', [SchoolAssetController::class, 'store'])->name('schoolassets.store');
        Route::get('/schoolassets/{id}', [SchoolAssetController::class, 'show'])->name('schoolassets.show');
        Route::get('/schoolassets/{id}/edit', [SchoolAssetController::class, 'edit'])->name('schoolassets.edit');
        Route::put('/schoolassets/{id}', [SchoolAssetController::class, 'update'])->name('schoolassets.update');
        Route::delete('/schoolassets/{id}', [SchoolAssetController::class, 'destroy'])->name('schoolassets.destroy');
        // For the Teacher Fees Payment routes
        Route::get('/teacherfeespayment/create', [TeacherFeesPaymentController::class, 'create'])->name('teacherfeespayment.create');
        Route::post('/teacherfeespayment', [TeacherFeesPaymentController::class, 'store'])->name('teacherfeespayment.store');
        Route::get('/teacherfeespayment/{id}/edit', [TeacherFeesPaymentController::class, 'edit'])->name('teacherfeespayment.edit');
        Route::put('/teacherfeespayment/{id}', [TeacherFeesPaymentController::class, 'update'])->name('teacherfeespayment.update');
        Route::delete('/teacherfeespayment/{id}', [TeacherFeesPaymentController::class, 'destroy'])->name('teacherfeespayment.destroy');
        Route::get('/unpaidteachers', [TeacherFeesPaymentController::class, 'unpaidTeacher'])->name('teacherfeespayment.unpaid');

        // Staff Attendance
        Route::get('/staffattendance', [StaffAttendanceController::class, 'index'])->name('staffAttendance.index');
        Route::get('/staffattendance/create', [StaffAttendanceController::class, 'create'])->name('staffAttendance.create');
        Route::post('/staffattendance/store', [StaffAttendanceController::class, 'store'])->name('staffAttendance.store');
        Route::get('/staffattendance/edit/{id}', [StaffAttendanceController::class, 'edit'])->name('staffAttendance.edit');
        Route::put('/staffattendance/update/{id}', [StaffAttendanceController::class, 'update'])->name('staffAttendance.update');
        Route::delete('/staffattendance/delete/{id}', [StaffAttendanceController::class, 'destroy'])->name('staffAttendance.destroy');
        Route::get('/staffAttendance/{id}', [StaffAttendanceController::class, 'showStaffAttendanceById'])->name('staffAttendance.showStaffAttendanceById');
        //Teacher assigned list
        Route::get('/assigned-teachers', [AssignedTeacherController::class, 'showAssignedTeachers'])->name('assigned.teachers.index');
        Route::get('/assigned-teacher/{id}/edit', [AssignedTeacherController::class, 'editAssignedTeacher'])->name('assigned-teacher.edit');
        Route::put('/assigned-teacher/{id}', [AssignedTeacherController::class, 'updateAssignedTeacher'])->name('assigned-teacher.update');
        Route::delete('assigned-teacher/{id}', [AssignedTeacherController::class, 'destroy'])->name('assigned-teacher.destroy');
        Route::get('assigned-teacher/create', [AssignedTeacherController::class, 'create'])->name('assigned-teacher.create');
        //Quarly CPR
        Route::get('/quarlyCpr/create', [QuarlyCprController::class, 'create'])->name('quarly-cpr.create');
        Route::post('/quarlyCpr/store', [QuarlyCprController::class, 'store'])->name('quarly-cpr.store');
        Route::get('/quarlyCpr/index', [QuarlyCprController::class, 'index'])->name('quarly-cpr.index');
        Route::get('/quarlyCpr/{id}/edit', [QuarlyCprController::class, 'edit'])->name('quarly-cpr.edit');
        Route::put('/quarlyCpr/{id}', [QuarlyCprController::class, 'update'])->name('quarly-cpr.update');
        Route::delete('/quarlyCpr/{id}', [QuarlyCprController::class, 'destroy'])->name('quarly-cpr.destroy');
        // Export CPR
        Route::get('/print-daily/{id}', [ExportCprController::class, 'printDaily'])->name('export-cpr.print.daily');
        Route::get('/print-monthly/{id}', [ExportCprController::class, 'printMonthly'])->name('export-cpr.print.monthly');
        Route::get('/print-quarterly/{id}', [ExportCprController::class, 'printQuarterly'])->name('export-cpr.print.quarterly');
        // Menu Permission
        Route::get('/menu-permissions/create', [MenuPermissionController::class, 'create'])->name('menu-permissions.create');
        Route::post('/menu-permissions', [MenuPermissionController::class, 'store'])->name('menu-permissions.store');
        //Region State
        Route::get('/regionstates', [RegionStateController::class, 'index'])->name('regionstates.index');
        Route::get('/regionstates/create', [RegionStateController::class, 'create'])->name('regionstates.create');
        Route::post('/regionstates', [RegionStateController::class, 'store'])->name('regionstates.store');
        Route::get('/regionstates/{id}/edit', [RegionStateController::class, 'edit'])->name('regionstates.edit');
        Route::put('/regionstates/{id}/update', [RegionStateController::class, 'update'])->name('regionstates.update');
        Route::delete('/regionstates/{id}', [RegionStateController::class, 'destroy'])->name('regionstates.destroy');
        //Distincts
        Route::get('/distincts', [DistinctController::class, 'index'])->name('distincts.index');
        Route::get('/distincts/create', [DistinctController::class, 'create'])->name('distincts.create');
        Route::post('/distincts', [DistinctController::class, 'store'])->name('distincts.store');
        Route::get('/distincts/{id}/edit', [DistinctController::class, 'edit'])->name('distincts.edit');
        Route::put('/distincts/{id}', [DistinctController::class, 'update'])->name('distincts.update');
        Route::delete('/distincts/{id}', [DistinctController::class, 'destroy'])->name('distincts.destroy');
        Route::get('/distincts-by-region/{region_id}', [DistinctController::class, 'getByRegion']);
        //Roles
        Route::get('/roles', [RoleController::class, 'index'])->name('roles.index');
        Route::get('/roles/create', [RoleController::class, 'create'])->name('roles.create');
        Route::post('/roles', [RoleController::class, 'store'])->name('roles.store');
        Route::get('/roles/{id}/edit', [RoleController::class, 'edit'])->name('roles.edit');
        Route::put('/roles/{id}', [RoleController::class, 'update'])->name('roles.update');
        Route::delete('/roles/{id}', [RoleController::class, 'destroy'])->name('roles.destroy');
        // Student Data Migration
        Route::get('/student-data-migration', [UserController::class, 'studentDataMigration'])->name('student.studentDataMigration');
        Route::get('/students/datamigration/download',  [UserController::class, 'downloadStudentMigrationExcel'])->name('student.datamigration.download');
        Route::post('/students/datamigration/import', [UserController::class, 'importStudentData'])->name('student.datamigration.import');
        //holiday

        Route::get('/holidays/create', [HolidayController::class, 'create'])->name('holidays.create');
        Route::post('/holidays/store', [HolidayController::class, 'store'])->name('holidays.store');
        Route::get('/holidays/{id}/edit', [HolidayController::class, 'edit'])->name('holidays.edit');
        Route::put('/holidays/{id}/update', [HolidayController::class, 'update'])->name('holidays.update');
        Route::delete('/holidays/{id}/destroy', [HolidayController::class, 'destroy'])->name('holidays.destroy');
        Route::get('/holidays/generate_sat_sun_holiday', [HolidayController::class, 'createGenerateSatandSundayHoliday'])->name('holidays.generate_sat_sun_holiday');
        Route::post('/holidays/store_generate_sat_sun_holiday', [HolidayController::class, 'storeGenerateSatandSundayHoliday'])->name('holidays.store_generate_sat_sun_holiday');
        //course teacher
        Route::get('courses/teachers', [AssignedTeacherController::class, 'getTeacherCourses'])->name('course.teacher.list');
        Route::get('courses/student/{student_id}', [CourseController::class, 'getStudentCourses'])->name('course.student.list');
        // Assignment
        Route::get('courses/assignments', [AssignmentController::class, 'getCourseAssignments'])->name('assignment.list');
        Route::get('courses/assignments/create', [AssignmentController::class, 'create'])->name('assignment.create');
        Route::post('courses/assignments/create', [AssignmentController::class, 'store'])->name('assignment.store');
        //personal type
        Route::get('/personalType/create', [PersonalTypeController::class, 'create'])->name('personal-types.create');
        Route::post('/personalType/store', [PersonalTypeController::class, 'store'])->name('personal-types.store');
        Route::get('/personalType', [PersonalTypeController::class, 'index'])->name('personal-types.index');
        Route::get('/personalType/{personalType}/edit', [PersonalTypeController::class, 'edit'])->name('personal-types.edit');
        Route::put('/personalType/{personalType}', [PersonalTypeController::class, 'update'])->name('personal-types.update');
        Route::delete('/personalType/{personalType}', [PersonalTypeController::class, 'destroy'])->name('personal-types.destroy');

        Route::get('/promotions/preview-certificate/{student}', [PromotionController::class, 'previewCertificates'])->name('promotions.previewCertificates');
        Route::post('/promotions/generate-certificates', [PromotionController::class, 'generateCertificates'])->name('promotions.generateCertificates');

        Route::get('/schoolLocations', [SchoolLocationController::class, 'index'])
            ->name('schoolLocations.index');

        // Create Form
        Route::get('/schoolLocations/create', [SchoolLocationController::class, 'create'])
            ->name('schoolLocations.create');

        // Store
        Route::post('/schoolLocations/store', [SchoolLocationController::class, 'store'])
            ->name('schoolLocations.store');

        // Edit Form
        Route::get('/schoolLocations/{id}/edit', [SchoolLocationController::class, 'edit'])
            ->name('schoolLocations.edit');

        // Update
        Route::put('/schoolLocations/{id}/update', [SchoolLocationController::class, 'update'])
            ->name('schoolLocations.update');

        // Delete
        Route::delete('/schoolLocations/{id}/delete', [SchoolLocationController::class, 'destroy'])
            ->name('schoolLocations.destroy');
    });

    // Student Routes Access Only
    Route::middleware(['auth', 'role:Student'])->group(function () {
        Route::get('/student-dashboard', [StudentDashboardController::class, 'index'])->name('student-dashboard');
        // Route::get('/export-cpr/{id}', [ExportCprController::class, 'index'])->name('export-cpr.index');
        // Route::get('/studentAttendance/{id}', [StudentAttendanceController::class, 'showAttendanceById'])->name('studentAttendance.showAttendanceById');
    });

    //student and admin access
    Route::middleware(['auth', 'role:Admin,Student'])->group(function () {
        Route::get('schoolfeespayment', [SchoolFeesPaymentController::class, 'index'])->name('schoolfeespayment.index');
        Route::get('schoolfeespayment/{id}', [SchoolFeesPaymentController::class, 'show'])->name('schoolfeespayment.show');
        Route::get('/print-schoolfeespayment/{id}', [SchoolFeesPaymentController::class, 'printSchoolFeesPayment'])->name('schoolfeespayment.print');
    });

    // Subject Teacher Routes Access Only
    Route::middleware(['auth', 'role:Teacher', 'teacher.type:class-owner'])->group(function () {
        Route::get('/class-owner-teacher-dashboard', [ClassOwnerTeacherDashboardController::class, 'index'])
            ->name('class-owner-teacher-dashboard');
    });
    Route::middleware(['auth', 'role:Teacher', 'teacher.type:subject-teacher'])->group(function () {
        Route::get('/subject-teacher-dashboard', [SubjectTeacherDashboardController::class, 'index'])
            ->name('subject-teacher-dashboard');
    });

    Route::middleware(['auth', 'role:Teacher,Staff'])->group(function () {
        Route::get('/staffattendance/checkinoutlist', [StaffAttendanceController::class, 'checkinoutlist'])->name('staffattendance.checkinoutlist');
        Route::post('/staffattendance/checkout', [StaffAttendanceController::class, 'checkOut'])->name('staffattendance.checkout');
        Route::get('/staffattendance/checkinoutlists', [StaffAttendanceController::class, 'checkinoutlists'])->name('staffattendance.checkinoutlists');
        Route::post('/staffattendance/checkin', [StaffAttendanceController::class, 'checkIn'])->name('staffattendance.checkin');
    });

    // Admin, SysAdmin, Teacher Routes Access
    Route::middleware(['auth', 'role:Admin,SysAdmin,Teacher'])->group(function () {

        // For the Teacher Fees Payment routes
        Route::get('/teacherfeespayment/list', [TeacherFeesPaymentController::class, 'index'])->name('teacherfeespayment.list');
        Route::get('/teacherfeespayment/{id}', [TeacherFeesPaymentController::class, 'show'])->name('teacherfeespayment.show');
        Route::get('/teacherfeespayment/print/{id}', [TeacherFeesPaymentController::class, 'printTeacherFeesPayment'])->name('teacherfeespayment.print');
        //Student
        Route::get('/students/add', [UserController::class, 'createStudent'])->name('student.create');
        Route::post('student/store', [UserController::class, 'storeStudent'])->name('student.store');
        Route::get('/students', [UserController::class, 'getStudentList'])->name('student.list');
        Route::get('/get-sections', [UserController::class, 'getSections'])->name('sections.byClass');
        Route::get('/sections/by-class', [SectionController::class, 'getSectionsByClass'])->name('sections.by.class');
        Route::get('/students/{id}', [UserController::class, 'editStudent'])->name('student.edit');
        Route::post('student/update', [UserController::class, 'updateStudent'])->name('student.update');
        Route::get('/students/profile/{id}', [UserController::class, 'showStudentProfile'])->name('student.profile');
        Route::get('/students/attendance/{id}', [AttendanceController::class, 'showStudentAttendance'])->name('student.attendance');
        Route::delete('/students/{id}', [UserController::class, 'destroyStudent'])->name('student.destroy');
        //Exams
        Route::get('/exams', [ExamController::class, 'index'])->name('exam.list');
        Route::get('/exams/add', [ExamController::class, 'create'])->name('exam.create');
        Route::post('/exams/store', [ExamController::class, 'store'])->name('exam.store');
        Route::get('/exams/{exam}/edit', [ExamController::class, 'edit'])->name('exam.edit');
        Route::delete('/examsDelete/{id}', [ExamController::class, 'destroy'])->name('exam.delete');
        Route::put('/exams/{exam}', [ExamController::class, 'update'])->name('exam.update');
        //exam rules
        Route::get('/exams/rules', [ExamRuleController::class, 'index'])->name('exam.rule.list');
        Route::get('/exams/rules/add', [ExamRuleController::class, 'create'])->name('exam.rule.create');
        Route::post('/exams/rules/store', [ExamRuleController::class, 'store'])->name('exam.rule.store');
        Route::delete('/exams/rules/{id}/delete', [ExamRuleController::class, 'delete'])->name('exam.rule.delete');
        Route::get('/exams/rules/{exam_rule_id}/edit', [ExamRuleController::class, 'edit'])->name('exam.rule.edit');
        Route::post('/exams/rules/update', [ExamRuleController::class, 'update'])->name('exam.rule.update');
        //grade
        Route::get('/exams/grade/create', [GradingSystemController::class, 'create'])->name('exam.grade.system.create');
        Route::post('/exams/grade/store', [GradingSystemController::class, 'store'])->name('exam.grade.system.store');
        Route::get('/exams/grade', [GradingSystemController::class, 'index'])->name('exam.grade.system.list');
        Route::get('/exams/grade/rules/add', [GradeRuleController::class, 'create'])->name('exam.grade.system.rule.create');
        Route::post('/exams/grade/rule/store', [GradeRuleController::class, 'store'])->name('exam.grade.system.rule.store');
        Route::get('/exams/grade/rules', [GradeRuleController::class, 'index'])->name('exam.grade.system.rule.list');
        Route::post('/exams/grade/rule/delete', [GradeRuleController::class, 'destroy'])->name('exam.grade.system.rule.delete');
        // marks
        Route::get('/marks', [MarkController::class, 'showCourseMark'])->name('course.mark');
        // Attendance
        Route::get('/studentAttendance/create', [StudentAttendanceController::class, 'create'])->name('studentAttendance.create');
        Route::post('/studentAttendance/store', [StudentAttendanceController::class, 'store'])->name('studentAttendance.store');
        Route::get('/studentAttendance', [StudentAttendanceController::class, 'index'])->name('studentAttendance.index');
        Route::get('/studentAttendance/{id}', [StudentAttendanceController::class, 'showAttendanceById'])->name('studentAttendance.showAttendanceById');
        Route::get('/studentAttendance/{id}/edit', [StudentAttendanceController::class, 'edit'])->name('studentAttendance.edit');
        Route::delete('/studentAttendance/{id}/delete', [StudentAttendanceController::class, 'destroy'])->name('studentAttendance.delete');
        Route::put('/studentAttendance/{id}', [StudentAttendanceController::class, 'update'])->name('studentAttendance.update');
        Route::get('/student-attendance-migration', [StudentAttendanceController::class, 'attendanceDataMigration'])->name('student.attendanceDataMigration');
        Route::get('/students/attendancemigrate/download',  [StudentAttendanceController::class, 'downloadFingerprintAttendanceTemplate'])->name('student.attendancedatamigration.download');
        Route::post('/students/attendancemigrate/import', [StudentAttendanceController::class, 'importFingerprintAttendanceData'])->name('student.attendancedatamigration.import');
        //Give Marks
        Route::get('/course/mark/create', [MarkController::class, 'create'])->name('course.mark.create');
        Route::post('/course/mark/store', [MarkController::class, 'store'])->name('course.mark.store');
        // Route::get('/course/marks/view', [MarkController::class, 'viewMarks'])->name('marks.view');
        Route::get('/marks/{mark}/edit', [MarkController::class, 'edit'])->name('marks.edit');
        Route::put('/marks/{mark}', [MarkController::class, 'update'])->name('marks.update');
        Route::delete('/marks/{mark}', [MarkController::class, 'destroy'])->name('marks.destroy');
        // Show the list of marks (index)
        Route::get('/course/mark/list', [MarkController::class, 'index'])->name('course.mark.list.show');
        // Attendance CRUD
        Route::resource('attendance', AttendanceController::class);
        //daily CPR
        Route::get('/dailyCpr/create', [DailyCprController::class, 'create'])->name('daily-cpr.create');
        Route::get('/dailyCpr/mobile', [DailyCprController::class, 'mobileCreate'])->name('daily-cpr.mobile');
        Route::post('/dailyCpr/store', [DailyCprController::class, 'store'])->name('daily-cpr.store');
        Route::get('/dailyCpr', [DailyCprController::class, 'index'])->name('daily-cpr.index');
        Route::get('/dailyCpr/{id}/edit', [DailyCprController::class, 'edit'])->name('daily-cpr.edit');
        Route::put('/dailyCpr/{id}/update', [DailyCprController::class, 'update'])->name('daily-cpr.update');
        Route::delete('/dailyCpr/{id}/destroy', [DailyCprController::class, 'destroy'])->name('daily-cpr.destroy');
        Route::get('/dailyCpr/review', [DailyCprController::class, 'review'])->name('daily-cpr.review');
        Route::post('/dailyCpr/confirmReview', [DailyCprController::class, 'confirmAllReview'])->name('daily-cpr.confirm-review');
        Route::post('/dailyCpr/{id}/confirmReviewByOne', [DailyCprController::class, 'confirmReviewByOne'])->name('daily-cpr.confirm-review-byOne');
        Route::post('/daily-cpr/update-grade', [DailyCPRController::class, 'updateGrade'])->name('daily-cpr.update-grade');
        Route::get('/daily-cpr/print', [DailyCPRController::class, 'print'])->name('daily-cpr.print');
        //monthly CPR
        Route::get('/monthlyCpr/create', [MonthlyCprController::class, 'create'])->name('monthly-cpr.create');
        Route::get('/monthlyCpr/mobile', [MonthlyCprController::class, 'mobileCreate'])->name('monthly-cpr.mobile');
        Route::post('/monthlyCpr/store', [MonthlyCprController::class, 'store'])->name('monthly-cpr.store');
        // Route::get('/monthlyCpr/index', [MonthlyCprController::class, 'index'])->name('monthly-cpr.index');
        Route::get('/monthly-cpr/{id}/edit', [MonthlyCprController::class, 'edit'])->name('monthly-cpr.edit');
        Route::put('/monthly-cpr/{id}', [MonthlyCprController::class, 'update'])->name('monthly-cpr.update');
        Route::delete('/monthly-cpr/{id}', [MonthlyCprController::class, 'destroy'])->name('monthly-cpr.destroy');
        // export cpr
        // Route::get('/export-cpr/{id}', [ExportCprController::class, 'index'])->name('export-cpr.index');

        // Grading Rules
        Route::get('/grading-rules', [GradingRuleController::class, 'index'])->name('grading-rules.index');
        Route::get('/grading-rules/create', [GradingRuleController::class, 'create'])->name('grading-rules.create');
        Route::post('/grading-rules', [GradingRuleController::class, 'store'])->name('grading-rules.store');
        Route::get('/grading-rules/{id}/edit', [GradingRuleController::class, 'edit'])->name('grading-rules.edit');
        Route::put('/grading-rules/{id}', [GradingRuleController::class, 'update'])->name('grading-rules.update');
        Route::delete('/grading-rules/{id}', [GradingRuleController::class, 'destroy'])->name('grading-rules.destroy');
        Route::get('/get-courses-and-rules-by-class', [GradingRuleController::class, 'getCoursesAndRulesByClass'])
            ->name('get.courses.and.rules.by.class');
    });
    Route::get('/logout', [AuthController::class, 'logout'])->name('logout');
    Route::get('/change-password', [AuthController::class, 'updatePasword'])->name('password.edit');
    Route::post('/change-password', [AuthController::class, 'processUpdatePasword'])->name('password.update');
    Route::get('/students/{id}/reset-password', [AuthController::class, 'editStudentPassword'])->name('student.password.edit');
    Route::post('/students/{id}/reset-password', [AuthController::class, 'updateStudentPassword'])->name('student.password.update');
    Route::get('/export-cpr/{id}', [ExportCprController::class, 'index'])->name('export-cpr.index');
    Route::get('/course/marks/view', [MarkController::class, 'viewMarks'])->name('marks.view');
    Route::get('/monthlyCpr/index', [MonthlyCprController::class, 'index'])->name('monthly-cpr.index');
    Route::get('/studentAttendance/{id}', [StudentAttendanceController::class, 'showAttendanceById'])->name('studentAttendance.showAttendanceById');
    Route::get('/holidays', [HolidayController::class, 'index'])->name('holidays.index');
    Route::get('/notice', [NoticeController::class, 'index'])->name('notice.index');

    //User
    Route::get('/users/add', [UserController::class, 'createUser'])->name('users.create');
    Route::post('users/store', [UserController::class, 'storeUser'])->name('users.store');
    Route::get('/users', [UserController::class, 'userList'])->name('users.list');
    Route::get('/users/{id}', [UserController::class, 'editUser'])->name('users.edit');
    Route::get('/users/reset-password/{id}', [UserController::class, 'editResetPassword'])->name('users.resetpwd.edit');
    Route::post('/users/reset-password/{id}', [UserController::class, 'resetPassword'])->name('users.resetpwd');
    Route::put('users/update/{id}', [UserController::class, 'updateUser'])->name('users.update');
    Route::delete('/users/{id}', [UserController::class, 'destroyUser'])->name('users.destroy');

    Route::middleware(['auth'])->group(function () {

        Route::get('/messagebox', [MessageBoxController::class, 'index'])
            ->name('messagebox.index');

        Route::get('/messagebox/create', [MessageBoxController::class, 'create'])
            ->name('messagebox.create');

        Route::post('/messagebox/store', [MessageBoxController::class, 'store'])
            ->name('messagebox.store');

        Route::get('/messagebox/{id}', [MessageBoxController::class, 'show'])
            ->name('messagebox.show');

        // ✅ ADD THIS (EDIT PAGE)
        Route::get('/messagebox/{id}/edit', [MessageBoxController::class, 'edit'])
            ->name('messagebox.edit');

        // ✅ ADD THIS (UPDATE DATA)
        Route::put('/messagebox/{id}', [MessageBoxController::class, 'update'])
            ->name('messagebox.update');

        Route::delete('/messagebox/{id}', [MessageBoxController::class, 'destroy'])
            ->name('messagebox.destroy');

        Route::post('/messagebox/{id}/comment', [MessageBoxController::class, 'saveComment'])
            ->name('messagebox.saveComment');
    });

    //     Route::middleware(['auth'])->group(function () {
    //     Route::get('/suggestions/create', [SuggestionBoxController::class, 'create'])->name('suggestions.create');
    //     Route::post('/suggestions/store', [SuggestionBoxController::class, 'store'])->name('suggestions.store');
    // });

    // Route::middleware(['auth', 'role:Admin,SysAdmin,Teacher'])->group(function () {
    //     Route::get('/suggestions', [SuggestionBoxController::class, 'index'])->name('suggestions.index');
    //     Route::get('/suggestions/{id}', [SuggestionBoxController::class, 'show'])->name('suggestions.show');
    //     Route::delete('/suggestions/{id}', [SuggestionBoxController::class, 'destroy'])->name('suggestions.destroy');
    // });
    Route::get('/leaverequests', [LeaveRequestController::class, 'index'])->name('leaverequests.index');
    Route::get('/leaverequests/create', [LeaveRequestController::class, 'create'])->name('leaverequests.create');
    Route::post('/leaverequests/store', [LeaveRequestController::class, 'store'])->name('leaverequests.store');
    Route::get('/leaverequests/{id}', [LeaveRequestController::class, 'show'])->name('leaverequests.show');
    Route::get('/leaverequests/{id}/edit', [LeaveRequestController::class, 'edit'])->name('leaverequests.edit');
    Route::put('/leaverequests/{id}', [LeaveRequestController::class, 'update'])->name('leaverequests.update');
    Route::delete('/leaverequests/{id}', [LeaveRequestController::class, 'destroy'])->name('leaverequests.destroy');

    // Expense routes
Route::get('/expenses', [ExpenseController::class, 'index'])->name('expenses.index');
Route::get('/expenses/create', [ExpenseController::class, 'create'])->name('expenses.create');
Route::post('/expenses', [ExpenseController::class, 'store'])->name('expenses.store');
Route::get('/expenses/report', [ExpenseController::class, 'expenseReport'])->name('expensesreport.index');
Route::get('/expenses/export', [ExpenseController::class, 'exportExpenseReport'])->name('expensesreport.export');
Route::get('/expenses/{id}', [ExpenseController::class, 'show'])->name('expenses.show');
Route::get('/expenses/{id}/edit', [ExpenseController::class, 'edit'])->name('expenses.edit');
Route::put('/expenses/{id}', [ExpenseController::class, 'update'])->name('expenses.update');
Route::delete('/expenses/{id}', [ExpenseController::class, 'destroy'])->name('expenses.destroy');


// ============================================================
// Expense Type
// ============================================================
Route::get('/expensetypes', [ExpenseTypeController::class, 'index'])->name('expensetypes.index');
Route::get('/expensetypes/create', [ExpenseTypeController::class, 'create'])->name('expensetypes.create');
Route::post('/expensetypes', [ExpenseTypeController::class, 'store'])->name('expensetypes.store');
Route::get('/expensetypes/{id}', [ExpenseTypeController::class, 'show'])->name('expensetypes.show');
Route::get('/expensetypes/{id}/edit', [ExpenseTypeController::class, 'edit'])->name('expensetypes.edit');
Route::put('/expensetypes/{id}', [ExpenseTypeController::class, 'update'])->name('expensetypes.update');
Route::delete('/expensetypes/{id}', [ExpenseTypeController::class, 'destroy'])->name('expensetypes.destroy');
});
