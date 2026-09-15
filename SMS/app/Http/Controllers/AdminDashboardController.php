<?php

namespace App\Http\Controllers;

use App\Interfaces\SchoolClassInterface;
use App\Interfaces\SchoolSessionInterface;
use App\Interfaces\UserInterface;
use App\Repositories\NoticeRepository;
use App\Repositories\PromotionRepository;
use App\Traits\SchoolSession;
use Illuminate\Http\Request;
use App\Models\SchoolClass;
use App\Models\Routine;
use App\Repositories\SchoolFeesPaymentRepository;
use App\Repositories\TeacherFeesPaymentRepository;
use App\Repositories\RoomAssetRepository;
use App\Repositories\SectionRepository;
use App\Repositories\AttendanceRepository;
use App\Repositories\HolidayRepository;
use Carbon\Carbon;

class AdminDashboardController extends Controller
{
    use SchoolSession;
    protected $schoolSessionRepository;
    protected $schoolClassRepository;
    protected $userRepository;
    protected $schoolFeesPaymentRepository;
    protected $teacherFeesPaymentRepository;
    protected $roomAssetRepository;
    protected $sectionRepository;
    protected $attendanceRepository;
    public function __construct(UserInterface $userRepository, SchoolSessionInterface $schoolSessionRepository, SchoolClassInterface $schoolClassRepository, SchoolFeesPaymentRepository $schoolFeesPaymentRepository, TeacherFeesPaymentRepository $teacherFeesPaymentRepository, RoomAssetRepository $roomAssetRepository, SectionRepository $sectionRepository, AttendanceRepository $attendanceRepository)
    {
        $this->userRepository = $userRepository;
        $this->schoolSessionRepository = $schoolSessionRepository;
        $this->schoolClassRepository = $schoolClassRepository;
        $this->schoolFeesPaymentRepository = $schoolFeesPaymentRepository;
        $this->teacherFeesPaymentRepository = $teacherFeesPaymentRepository;
        $this->roomAssetRepository = $roomAssetRepository;
        $this->sectionRepository = $sectionRepository;
        $this->attendanceRepository = $attendanceRepository;
    }
    public function index(Request $request)
    {
        $class_id = $request->query('class_id', 0);
        $asset_class_id = $request->query('asset_class_id', 0);
        $id = $request->query('id', 0);
        $current_school_session_id = $this->getSchoolCurrentSession();
        $classCount = $this->schoolClassRepository->getAllBySession($current_school_session_id)->count();
        $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);
        $studentCount = $this->userRepository->getAllStudentsBySessionCount($current_school_session_id);
        $promotionRepository = new PromotionRepository();
        $maleStudentsBySession = $promotionRepository->getMaleStudentsBySessionCount($current_school_session_id);
        $teacherCount = $this->userRepository->getAllTeachers()->count();
        $staffCount = $this->userRepository->getAllStaff()->count();
        $noticeRepository = new NoticeRepository();
        $notices = $noticeRepository->getActiveNotices($current_school_session_id);
        $holidayRepository = new HolidayRepository();
        $holidays = $holidayRepository->getIsShowOnNoticeHoliday($current_school_session_id);

        $teacher_id = $request->query('teacher_id');
        $query = Routine::with(['course', 'schoolClass', 'section'])->where('session_id', $current_school_session_id)->where('class_id', $class_id);
        $routines = $query->get()->sortBy('start')->groupBy('weekday');
        $classes = SchoolClass::where('session_id', $current_school_session_id)->get();
        // Get all teachers
        $teachers = $this->userRepository->getAllTeachers();
        $month = $request->get('month');
        $schoolFee_month = $request->get('schoolFee-month');
        $salary_payment_month = $request->get('salary-payment-month');
        $year = $request->get('year');
        $paidSchoolFeesStudentsCount = $this->schoolFeesPaymentRepository->paidSchoolFeesStudentsCount($schoolFee_month);
        $unpaidSchoolFeesStudentsCount = $this->schoolFeesPaymentRepository->unpaidSchoolFeesStudentsCount($schoolFee_month);
        // Teacher salary counts
        $paidTeacherSalaryCount = $this->teacherFeesPaymentRepository->paidTeacherSalaryCount($salary_payment_month);
        $unpaidTeacherSalaryCount = $this->teacherFeesPaymentRepository->unpaidTeacherSalaryCount($salary_payment_month);
        $totalPaidAmount = $this->schoolFeesPaymentRepository->getTotalPaidAmount($schoolFee_month);
        $totalPaidSalaryAmount = $this->teacherFeesPaymentRepository->getTotalPaidSalaryAmount($salary_payment_month);
        $studentsMFcount = $promotionRepository->getMaleFemaleStudentCount($current_school_session_id);
        $studentMaleCount   = $studentsMFcount->male_count ?? 0;
        $studentFemaleCount = $studentsMFcount->female_count ?? 0;

        $teachersMFcount = $this->userRepository->getMaleFemaleTeacherCount();
        $teacherMaleCount   = $teachersMFcount->male_count ?? 0;
        $teacherFemaleCount = $teachersMFcount->female_count ?? 0;
        $classroomcount = $this->sectionRepository->getClassRoomCountBySession($current_school_session_id);

        $attendanceDate = $request->query('attendance-date');
        try {
            $attendanceDate = $attendanceDate ? Carbon::createFromFormat('d/m/Y', $attendanceDate)->format('Y-m-d') : now()->toDateString();
        } catch (\Exception $e) {
            $attendanceDate = now()->toDateString();
        }
        $attendanceCount = $this->attendanceRepository->attendanceCount($current_school_session_id, $attendanceDate);

        $studentTakeFerryCount = $this->userRepository->getFerryStudentCount($current_school_session_id);
        $studentStayHostelCount = $this->userRepository->getHostelStudentCount($current_school_session_id);
        $maleStudentStayHostelCount = $this->userRepository->getMaleHostelStudentCount($current_school_session_id);
        $femaleStudentStayHostelCount = $this->userRepository->getFemaleHostelStudentCount($current_school_session_id);

        $totalOutcomes = $this->teacherFeesPaymentRepository->getTotalCost($month);
        $assetCosts = $this->teacherFeesPaymentRepository->getTotalAssetCosts($month);
        $teacherFeePaymentCosts = $this->teacherFeesPaymentRepository->getTotalTeacherPayments($month);
        $totalImcomes = $this->schoolFeesPaymentRepository->getTotalImcome($month);
        $semesterMonths = $this->schoolSessionRepository->getCurrentSession();
        // dd($semesterMonths);
        // Get total asset cost by grade
        if ($class_id === 'other') {
            $assetCostsByGrade = $this->roomAssetRepository->getTotalAssetCostByGrade(null, true, $id);
        } else {
            $assetCostsByGrade = $this->roomAssetRepository->getTotalAssetCostByGrade($asset_class_id, $id);
        }
        $data = [
            'classCount'    => $classCount,
            'studentCount'  => $studentCount,
            'teacherCount'  => $teacherCount,
            'staffCount'    => $staffCount,
            'notices'       => $notices,
            'maleStudentsBySession' => $maleStudentsBySession,
            'routines' => $routines,
            'classes' => $classes,
            'teachers' => $teachers,
            'class_id' => $class_id,
            'teacher_id' => $teacher_id,
            'paidSchoolFeesStudentsCount' => $paidSchoolFeesStudentsCount,
            'unpaidSchoolFeesStudentsCount' => $unpaidSchoolFeesStudentsCount,
            'paidTeacherSalaryCount' => $paidTeacherSalaryCount,
            'unpaidTeacherSalaryCount' => $unpaidTeacherSalaryCount,
            'assetCostsByGrade' => $assetCostsByGrade,
            'school_classes' => $school_classes,
            'totalPaidAmount' => $totalPaidAmount,
            'totalPaidSalaryAmount' => $totalPaidSalaryAmount,
            'studentMaleCount' => $studentMaleCount,
            'studentFemaleCount' => $studentFemaleCount,
            'teacherMaleCount' => $teacherMaleCount,
            'teacherFemaleCount' => $teacherFemaleCount,
            'classroomcount' => $classroomcount,
            'attendance' => $attendanceCount,
            'studentTakeFerryCount' => $studentTakeFerryCount,
            'studentStayHostelCount' => $studentStayHostelCount,
            'totalOutcomes' => $totalOutcomes,
            'totalImcomes' => $totalImcomes,
            'maleStudentStayHostelCount' => $maleStudentStayHostelCount,
            'femaleStudentStayHostelCount' => $femaleStudentStayHostelCount,
            'holidays' => $holidays,
            'assetCosts' => $assetCosts,
            'teacherFeePaymentCosts' => $teacherFeePaymentCosts,
            'semesterMonths' => $semesterMonths,
        ];
        // return response()->json(['notices'=>$notices->data]);
        return view('dashboard.admin-dashboard', $data);
    }
}
