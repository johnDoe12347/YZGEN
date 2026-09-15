<?php

namespace App\Http\Controllers;

use App\Interfaces\SchoolClassInterface;
use App\Interfaces\SchoolSessionInterface;
use App\Interfaces\UserInterface;
use App\Models\Menu;
use App\Repositories\NoticeRepository;
use App\Repositories\PromotionRepository;
use App\Traits\SchoolSession;
use Illuminate\Http\Request;
use App\Models\SchoolClass;
use App\Models\Routine;
use App\Repositories\SchoolFeesPaymentRepository;
use App\Repositories\TeacherFeesPaymentRepository;
use App\Repositories\RoomAssetRepository;
use Illuminate\Support\Facades\Auth;

class HomeController extends Controller
{
    use SchoolSession;
    protected $schoolSessionRepository;
    protected $schoolClassRepository;
    protected $userRepository;
    protected $schoolFeesPaymentRepository;
    protected $teacherFeesPaymentRepository;
    protected $roomAssetRepository;
    public function __construct(UserInterface $userRepository, SchoolSessionInterface $schoolSessionRepository, SchoolClassInterface $schoolClassRepository, SchoolFeesPaymentRepository $schoolFeesPaymentRepository, TeacherFeesPaymentRepository $teacherFeesPaymentRepository, RoomAssetRepository $roomAssetRepository)
    {
        $this->userRepository = $userRepository;
        $this->schoolSessionRepository = $schoolSessionRepository;
        $this->schoolClassRepository = $schoolClassRepository;
        $this->schoolFeesPaymentRepository = $schoolFeesPaymentRepository;
        $this->teacherFeesPaymentRepository = $teacherFeesPaymentRepository;
        $this->roomAssetRepository = $roomAssetRepository;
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
        $notices = $noticeRepository->getActiveNotices($current_school_session_id, $class_id);
        $teacher_id = $request->query('teacher_id');

        $query = Routine::with(['course', 'schoolClass', 'section'])
            ->where('session_id', $current_school_session_id);

        if (!empty($class_id)) {
            $query->where('class_id', $class_id);
        }

        if (!empty($teacher_id)) {
            $query->where('teacher_id', $teacher_id);
        }

        $routines = $query->get()->sortBy('start')->groupBy('weekday');
        $classes = SchoolClass::where('session_id', $current_school_session_id)->get();

        // Get all teachers
        $teachers = $this->userRepository->getAllTeachers();
        $month = $request->get('month');
        $monthForSchoolFees = $request->get('monthforSchoolFees');
        $paidSchoolFeesStudentsCount = $this->schoolFeesPaymentRepository->paidSchoolFeesStudentsCount($monthForSchoolFees);
        $unpaidSchoolFeesStudentsCount = $this->schoolFeesPaymentRepository->unpaidSchoolFeesStudentsCount($monthForSchoolFees);
        // Teacher salary counts
        $paidTeacherSalaryCount = $this->teacherFeesPaymentRepository->paidTeacherSalaryCount($month);
        $unpaidTeacherSalaryCount = $this->teacherFeesPaymentRepository->unpaidTeacherSalaryCount($month);
        $totalPaidAmount = $this->schoolFeesPaymentRepository->getTotalPaidAmount($monthForSchoolFees);
        $totalPaidSalaryAmount = $this->teacherFeesPaymentRepository->getTotalPaidSalaryAmount($month);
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
            'totalPaidSalaryAmount' => $totalPaidSalaryAmount
        ];
        // return response()->json(['notices'=>$notices->data]);
        return view('dashboard', $data);
    }
}
