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
use App\Repositories\AssignedTeacherRepository;
use App\Repositories\AttendanceRepository;
use Carbon\Carbon;
use App\Repositories\HolidayRepository;

class ClassOwnerTeacherDashboardController extends Controller
{
    use SchoolSession;
    protected $schoolSessionRepository;
    protected $schoolClassRepository;
    protected $userRepository;
    protected $schoolFeesPaymentRepository;
    protected $teacherFeesPaymentRepository;
    protected $roomAssetRepository;
    protected $assignedTeacherRepository;
    protected $attendanceRepository;
    protected $promotionRepository;
    public function __construct(UserInterface $userRepository, SchoolSessionInterface $schoolSessionRepository, SchoolClassInterface $schoolClassRepository, SchoolFeesPaymentRepository $schoolFeesPaymentRepository, TeacherFeesPaymentRepository $teacherFeesPaymentRepository, RoomAssetRepository $roomAssetRepository, AssignedTeacherRepository $assignedTeacherRepository, AttendanceRepository $attendanceRepository, PromotionRepository $promotionRepository)
    {
        $this->userRepository = $userRepository;
        $this->schoolSessionRepository = $schoolSessionRepository;
        $this->schoolClassRepository = $schoolClassRepository;
        $this->schoolFeesPaymentRepository = $schoolFeesPaymentRepository;
        $this->teacherFeesPaymentRepository = $teacherFeesPaymentRepository;
        $this->roomAssetRepository = $roomAssetRepository;
        $this->assignedTeacherRepository = $assignedTeacherRepository;
        $this->attendanceRepository = $attendanceRepository;
        $this->promotionRepository = $promotionRepository;
    }
    public function index(Request $request)
    {
        $user = auth()->user();
        $class_id = $request->query('class_id');
        $current_school_session_id = $this->getSchoolCurrentSession();
        $school_classes = $this->schoolClassRepository->getClassesByTeacher($user->id, $current_school_session_id);
        $current_class_id = $class_id ?? ($school_classes->first()->id ?? null);
        $getSubjects = $this->assignedTeacherRepository->getTeacherSubjectsBySession($user->id, $current_school_session_id);
        $joinedDate  = $user->created_at->format('j F Y');
        $trc         = $user->trc;
        $teacherName = $user->last_name;
      
        $attendanceDate = $request->query('attendance-date');
        try {
            $attendanceDate = $attendanceDate? Carbon::createFromFormat('d/m/Y', $attendanceDate)->format('Y-m-d'): now()->toDateString();
        } catch (\Exception $e) {
            $attendanceDate = now()->toDateString();
        }
        $studentAttendance = $this->attendanceRepository->attendanceCountByTeacherSession($user->id, $current_school_session_id, $attendanceDate, $current_class_id);
        $attendanceCount = $this->attendanceRepository->attendanceCount($current_school_session_id, $attendanceDate);
        $classOwnerStudentsCount = $this->promotionRepository->getAllStudentsByOwnTeacherSessionCount($current_school_session_id, $user->id, $current_class_id);
        $noticeRepository = new NoticeRepository();
        $notices = $noticeRepository->showNotices($current_school_session_id, $current_class_id);
        $holidayRepository = new HolidayRepository();
        $holidays = $holidayRepository->getIsShowOnNoticeHoliday($current_school_session_id);
        
        // TIMETABLE (FILTERED)
        $times = Routine::select('start', 'end')
            ->distinct()
            ->orderBy('start')
            ->where('class_id', $current_class_id)
            ->get()
            ->map(function ($r) {
                return Carbon::parse($r->start)->format('h:i A') . '-' .
                    Carbon::parse($r->end)->format('h:i A');
            })
            ->toArray();

        // Break time
        $breakTime = '11:00 AM-12:00 PM';
        if (!in_array($breakTime, $times)) {
            $times[] = $breakTime;
        }

        usort(
            $times,
            fn($a, $b) =>
            strtotime(explode('-', $a)[0]) <=> strtotime(explode('-', $b)[0])
        );

        $days = ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday'];

        $routinesQuery = Routine::with(['course', 'teacher'])
            ->where('session_id', $current_school_session_id)
            ->where('class_id', $current_class_id);

        if ($class_id) {
            $routinesQuery->where('class_id', $class_id);
        }

        $routines = $routinesQuery->get()->groupBy('weekday');

        $weekMap = [
            1 => 'Monday',
            2 => 'Tuesday',
            3 => 'Wednesday',
            4 => 'Thursday',
            5 => 'Friday',
        ];

        // Init empty timetable
        $timetable = [];
        foreach ($days as $day) {
            foreach ($times as $time) {
                $timetable[$day][$time] = null;
            }
        }

        // Fill timetable
        foreach ($routines as $weekday => $dayRoutines) {
            $day = $weekMap[$weekday] ?? null;
            if (!$day) continue;

            foreach ($dayRoutines as $routine) {
                foreach ($times as $slot) {
                    [$slotStart, $slotEnd] = explode('-', $slot);

                    if (
                        strtotime($routine->start) <= strtotime($slotStart) &&
                        strtotime($routine->end)   >= strtotime($slotEnd)
                    ) {
                        $timetable[$day][$slot] = $routine;
                    }
                }
            }
        }
        $data = [
            'timetable'               => $timetable,
            'times'                   => $times,
            'school_classes'          => $school_classes,
            'getSubjects'             => $getSubjects,
            'joinedDate'              => $joinedDate,
            'trc'                     => $trc,
            'teacherName'             => $teacherName,
            'studentAttendance'       => $studentAttendance,
            'classOwnerStudentsCount' => $classOwnerStudentsCount,
            'notices'                 => $notices,
            'holidays'                => $holidays
        ];
        return view('dashboard.class-owner-teacher-dashboard', $data);
    }
}
