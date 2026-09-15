<?php

use App\Http\Controllers\AcademicSettingController;
use App\Http\Controllers\StudentAttendanceController;
use App\Http\Controllers\TownshipDashboardController;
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
use App\Http\Controllers\DailyCprController;
use App\Http\Controllers\DashboardController;
use App\Http\Controllers\ExportCprController;
use App\Http\Controllers\LocaleController;
use App\Http\Controllers\MenuPermissionController;
use App\Http\Controllers\MonthlyCprController;
// use App\Http\Controllers\PersonalTypeController;
use App\Http\Controllers\QuarlyCprController;
use App\Http\Controllers\RoomAssetController;
use App\Http\Controllers\TownshipController;
use App\Http\Controllers\SchoolFeesPaymentController;
use App\Http\Controllers\SchoolInfoController;
use App\Http\Controllers\StaffAttendanceController;
use App\Http\Controllers\StudentsController;
use App\Http\Controllers\TeacherFeesPaymentController;
use App\Http\Controllers\RegionStateController;
use App\Http\Controllers\DistinctController;
use App\Http\Controllers\ReportController;

//temepory remove for home page (request from Ko Jane (oct,13,2025))
// Route::get('/', function () {
//     return view('homepage');
// })->name('homepage');

//check extensions status
Route::get('/check-extensions', function () {
    return [
        'zip' => class_exists('ZipArchive'),
        'xml' => extension_loaded('xml'),
        'mbstring' => extension_loaded('mbstring'),
    ];
});
Route::get('/', function () {
    if (auth()->check()) {
        $user = auth()->user();
        if ($user->role == 'Admin' || $user->role == 'SysAdmin' || $user->role == 'Staff' || $user->role == 'HeadOffice') {
            return redirect()->route('dashboard');
        } elseif ($user->role == 'TownshipUserRole') {
            return redirect()->route('townshipDashboard');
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
//check memory limit
Route::get('/check-memory', fn() => ini_get('memory_limit'));
// Route::get('/', function () {
//     return view('login');
// })->name('login');
Route::group(['middleware' => 'guest'], function () {
    Route::get('/login', [AuthController::class, 'login'])->name('login');
    Route::post('/login', [AuthController::class, 'process'])->name('login.process');
});
Route::middleware(['auth', 'localization'])->group(function () {
    Route::get('/students/excel', [StudentsController::class, 'studentExportExcelFile'])->name('student.exportExcelFile');
    Route::get('/report/reportcampexcel', [ReportController::class, 'reportCampexportExcelFile'])->name('report.reportCampexportExcelFile');
    Route::middleware(['auth', 'role:Admin,SysAdmin,Staff,HeadOffice'])->group(function () {
        Route::get('/dashboard', [DashboardController::class, 'index'])->name('dashboard');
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
        Route::post('sessionYear/browse', [SchoolSessionController::class, 'selectBrowse'])->name('sessionYear.browse');
        Route::get('/section', [SectionController::class, 'getByClassId'])->name('get.sections.courses.by.classId');
        //Semester
        Route::post('semester/store', [SemesterController::class, 'store'])->name('semester.store');

        Route::get('/students/{id}/reset-password', [AuthController::class, 'editStudentPassword'])->name('student.password.edit');
        Route::post('/students/{id}/reset-password', [AuthController::class, 'updateStudentPassword'])->name('student.password.update');
        Route::get('/get-sections', [UserController::class, 'getSections'])->name('sections.byClass');
        Route::get('/students/{id}', [StudentsController::class, 'edit'])->name('student.edit');
        Route::put('student/update/{id}', [StudentsController::class, 'update'])->name('student.update');

        // Route::get('/students/attendance/{id}', [AttendanceController::class, 'showStudentAttendance'])->name('student.attendance');
        Route::delete('/students/delete-all', [UserController::class, 'destroyAllStudents'])->name('student.destroyAll');
        Route::delete('/students/{id}', [UserController::class, 'destroyStudent'])->name('student.destroy');
        Route::delete('/students/delete-selected', [UserController::class, 'deleteSelected'])->name('student.deleteSelected');
        Route::delete('/students/bulk-delete', [StudentsController::class, 'bulkDelete'])->name('student.bulkDelete');
        Route::post('/students/inactive', [StudentsController::class, 'createStudentInactive'])->name('student.inactive');
        //Promotion
        Route::get('/promotions', [PromotionController::class, 'index'])->name('promotions.list');
        Route::get('/promotions/promote', [PromotionController::class, 'create'])->name('promotions.create');
        Route::post('/promotions/promote', [PromotionController::class, 'store'])->name('promotions.store');
        Route::post('/promotions/buldpromote', [PromotionController::class, 'bulkPromote'])->name('promotions.bulkPromote');
        Route::get('/menu-permissions/create', [MenuPermissionController::class, 'create'])->name('menu-permissions.create');
        Route::post('/menu-permissions', [MenuPermissionController::class, 'store'])->name('menu-permissions.store');
        Route::post('/menu-permissions/delete-selected', [MenuPermissionController::class, 'deleteSelected'])->name('menu-permissions.delete');

        Route::get('/school-infos', [SchoolInfoController::class, 'index'])->name('school-infos.index');
        Route::get('/school-infos/create', [SchoolInfoController::class, 'create'])->name('school-infos.create');
        Route::post('/school-infos', [SchoolInfoController::class, 'store'])->name('school-infos.store');
        Route::get('/school-infos/{id}/edit', [SchoolInfoController::class, 'edit'])->name('school-infos.edit');
        Route::put('/school-infos/{id}/update', [SchoolInfoController::class, 'update'])->name('school-infos.update');
        // Dashboard
        Route::get('/dashboard/getStudentpercentageForDonutChart', [DashboardController::class, 'getStudentpercentageForDonutChart']);
        Route::get('/dashboard/multiChartData', [DashboardController::class, 'getMultiChartData']);
        Route::get('/dashboard/townshipChartData', [DashboardController::class, 'getTownshipsCountByOrganization']);
        Route::get('/dashboard/studentGenderChartData', [DashboardController::class, 'getStudentGenderChartData']);

        //Township master setup
        Route::get('/townships', [TownshipController::class, 'index'])->name('townships.index');
        Route::get('/townships/create', [TownshipController::class, 'create'])->name('townships.create');
        Route::post('/townships', [TownshipController::class, 'store'])->name('townships.store');
        Route::get('/townships/{id}/edit', [TownshipController::class, 'edit'])->name('townships.edit');
        Route::put('/townships/{id}/update', [TownshipController::class, 'update'])->name('townships.update');
        Route::delete('/townships/{id}', [TownshipController::class, 'destroy'])->name('townships.destroy');
        Route::get('/townships-by-city', [UserController::class, 'getTownshipsByCity'])->name('townships.by.city');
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

        // Report
        Route::get('/report/list', [ReportController::class, 'studentsReportList'])->name('student-report.list');
        Route::get('/report/camp-report-list', [ReportController::class, 'campsReportList'])->name('camp-report.list');
        Route::get('/camp-report/print', [ReportController::class, 'campPrint'])->name('camp-report.print');
        Route::get('/students-report/print', [ReportController::class, 'studentPrint'])->name('students-report.print');
        Route::get('/school-infos/campExport', [SchoolInfoController::class, 'campExport'])->name('school-infos.campExport');
        // inactive student

        Route::get('/report/inactivestudent', [ReportController::class, 'inactiveStudentList'])->name('inactivestudentreport.list');
        Route::get('/report/inactivestudent/print', [ReportController::class, 'inactiveStudentListPrint'])->name('inactivereportstudents-report.print');
        Route::get('/report/reportstudentexcel', [ReportController::class, 'reportStudentexportExcelFile'])->name('report.reportexportExcelFile');
        Route::get('/report/inactivestudentexcel', [ReportController::class, 'reportInactivestudentExcel'])->name('report.reportInactivestudentExcel');
        Route::delete('/school-infos/bulk-delete', [SchoolInfoController::class, 'destroyAllSchools'])->name('school-infos.destroyAll');
        Route::post('/school-infos/inactive', [SchoolInfoController::class, 'inactiveSchools'])->name('school-infos.inactive');
        Route::get('/inactive-schools', [SchoolInfoController::class, 'inactiveSchoolList'])->name('inactive-schools.list');
        Route::get('/inactive-schools/print', [ReportController::class, 'printInactiveSchools'])->name('inactivereportshools-report.print');
        Route::get('/inactive-schools/export', [SchoolInfoController::class, 'exportInactiveSchoolsExcel'])->name('report.reportInactiveschoolExcel');
        // Users
        Route::get('/users/add', [UserController::class, 'createUser'])->name('users.create');
        Route::post('users/store', [UserController::class, 'storeUser'])->name('users.store');
        Route::get('/users', [UserController::class, 'userList'])->name('users.list');
        Route::get('/users/{id}', [UserController::class, 'editUser'])->name('users.edit');
        Route::get('/users/reset-password/{id}', [UserController::class, 'editResetPassword'])->name('users.resetpwd.edit');
        Route::post('/users/reset-password/{id}', [UserController::class, 'resetPassword'])->name('users.resetpwd');
        Route::put('users/update/{id}', [UserController::class, 'updateUser'])->name('users.update');
        Route::delete('/users/{id}', [UserController::class, 'destroyUser'])->name('users.destroy');
        Route::get('/students/{id}/reset-password', [AuthController::class, 'editStudentPassword'])->name('student.password.edit');
        Route::post('/students/{id}/reset-password', [AuthController::class, 'updateStudentPassword'])->name('student.password.update');
    });

    Route::middleware(['auth', 'role:TownshipUserRole'])->group(function () {
        Route::get('/township-dashboard', [TownshipDashboardController::class, 'index'])->name('townshipDashboard');
        Route::get('/townshipdashboard/multiChartData', [TownshipDashboardController::class, 'getMultiChartData']);
        Route::get('/townshipdashboard/townshipChartData', [TownshipDashboardController::class, 'getTownshipsCountByOrganization']);
        Route::get('/townshipdashboard/studentGenderChartData', [TownshipDashboardController::class, 'getStudentGenderChartData']);
    });

    Route::middleware(['auth', 'role:Admin,SysAdmin,Staff,HeadOffice,TownshipUserRole'])->group(function () {
        Route::post('sessionYear/browse', [SchoolSessionController::class, 'selectBrowse'])->name('sessionYear.browse');
        Route::get('/student/print', [StudentsController::class, 'print'])->name('student.print');
        // Route::get('/student/exportExcelFile', [StudentsController::class, 'exportExcelFile'])->name('student.exportExcelFile');
        //Student Data Migration
        Route::get('/student-data-migration', [UserController::class, 'studentDataMigration'])->name('student.studentDataMigration');
        Route::get('/students/datamigration/download',  [UserController::class, 'downloadStudentMigrationExcel'])->name('student.datamigration.download');
        Route::post('/students/datamigration/import', [UserController::class, 'importStudentData'])->name('student.datamigration.import');

        //Camp print
        Route::get('/school-infos/print', [SchoolInfoController::class, 'print'])->name('school-infos.print');
        Route::get('/school-infos/campExport', [SchoolInfoController::class, 'campExport'])->name('school-infos.campExport');

        Route::get('/student/add', [StudentsController::class, 'create'])->name('student.create');
        Route::post('student/store', [StudentsController::class, 'store'])->name('student.store');
        Route::get('/students', [StudentsController::class, 'index'])->name('student.list');
        Route::get('/students/profile/{id}', [StudentsController::class, 'showStudentProfile'])->name('student.profile');

        Route::get('locale/{lang}', [LocaleController::class, 'setLocale'])->name('locale.set');

        Route::get('/school-infos', [SchoolInfoController::class, 'index'])->name('school-infos.index');

        Route::get('/camp-townships-by-distinct', [TownshipController::class, 'getByDistinct']);
        Route::get('/distincts-by-region', [SchoolInfoController::class, 'getDistinctsByRegion']);
        // Route::get('/townships-by-distinct', [SchoolInfoController::class, 'townshipByDistinctId']);
        Route::get('/cities-by-township', [SchoolInfoController::class, 'getCitiesByTownship']);
        Route::get('/states-by-organization', [StudentsController::class, 'statesByOrg']);
        Route::get('/townships-by-org-distinct', [StudentsController::class, 'townshipByOrgandDistinctId']);
        Route::get('/townships-by-distinct', [StudentsController::class, 'townshipByDistinctId']);
        Route::get('/schools-by-state-township', [StudentsController::class, 'schoolsByStateTownship']);
        Route::get('/distincts-by-state', [StudentsController::class, 'distinctsByState']);
        Route::get('/address_by_school_info_id', [StudentsController::class, 'addressBySchoolInfoId']);

        Route::get('/logout', [AuthController::class, 'logout'])->name('logout');
        Route::get('/change-password', [AuthController::class, 'updatePasword'])->name('password.edit');
        Route::post('/change-password', [AuthController::class, 'processUpdatePasword'])->name('password.update');

        // Organization → State By Role
        Route::get('/states-by-organization-byrole', [StudentsController::class, 'statesByOrganizationByRole']);
        // State → District By Role
        Route::get('/distincts-by-state-byrole', [StudentsController::class, 'distinctsByStateByRole']);
        // District + Organization → Township By Role
        Route::get('/townships-by-org-distinct-byrole', [StudentsController::class, 'townshipByOrgAndDistinctByRole']);
        // Township → Camp By Role
        Route::get('/schools-by-state-township-byrole', [StudentsController::class, 'schoolsByStateAndTownshipByRole']);
        // Camp → Address By School Info ID By Role
        Route::get('/address_by_school_info_id_byrole', [StudentsController::class, 'addressBySchoolInfoIdByRole'])->name('address.by.school.byrole');

        // Grand Total List
        Route::get('/grandtotal', [ReportController::class, 'grandTotalList'])->name('grandtotal');
        Route::get('/grandtotal/excel', [ReportController::class, 'grandTotalExcel'])->name('grandtotal.excel');
        Route::get('/grandtotal/print', [ReportController::class, 'grandTotalPrint'])->name('grandtotal.print');
    });
});
