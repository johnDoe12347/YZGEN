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
use App\Repositories\HolidayRepository;
use Carbon\Carbon;

class StudentDashboardController extends Controller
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
        $user = auth()->user();
        $class_id = $request->query('class_id');
        $student = $this->userRepository->findStudent($user->id);
        $current_school_session_id = $this->getSchoolCurrentSession();
        $promotionRepository = new PromotionRepository();
        $promotion_info = $promotionRepository->getPromotionInfoById($current_school_session_id, $user->id);
        $current_student_class_id = $promotion_info ? $promotion_info->class_id : null;
        $studentName = $user->last_name;
        $joinedDate  = $user->created_at->format('j F Y');
        $noticeRepository = new NoticeRepository();
        $notices = $noticeRepository->showNotices($current_school_session_id, $current_student_class_id);
        $holidayRepository = new HolidayRepository();
        $holidays = $holidayRepository->getIsShowOnNoticeHoliday($current_school_session_id);
        $current_school_session_id = $this->getSchoolCurrentSession();
        $times = Routine::select('start', 'end')
            ->distinct()
            ->where('class_id', $current_student_class_id)
            ->orderBy('start')
            ->get()
            ->map(function ($r) {
                $start = Carbon::parse($r->start)->format('h:i A'); // e.g., 08:00 AM
                $end   = Carbon::parse($r->end)->format('h:i A');   // e.g., 08:45 AM
                return "{$start}-{$end}";
            })
            ->toArray();
        // Add break time (if not already in times)
        $breakTime = '11:00 AM-12:00 PM';
        if (!in_array($breakTime, $times)) {
            $times[] = $breakTime;
        }
        usort($times, function ($a, $b) {
            return strtotime(explode('-', $a)[0]) <=> strtotime(explode('-', $b)[0]);
        });
        $days = ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday'];
        $routinesQuery = Routine::with(['course', 'teacher'])
            ->where('session_id', $current_school_session_id)
            ->where('class_id', $current_student_class_id);
        $routines = $routinesQuery->get()->groupBy('weekday');
        $weekMap = [
            1 => 'Monday',
            2 => 'Tuesday',
            3 => 'Wednesday',
            4 => 'Thursday',
            5 => 'Friday',
        ];
        $timetable = [];
        // init grid
        foreach ($days as $day) {
            foreach ($times as $time) {
                $timetable[$day][$time] = null;
            }
        }
        // fill data
        foreach ($routines as $weekday => $dayRoutines) {
            $day = $weekMap[$weekday] ?? null;
            if (!$day) continue;
            foreach ($dayRoutines as $routine) {
                foreach ($times as $slot) {
                    [$slotStart, $slotEnd] = explode('-', $slot);
                    if (
                        strtotime($routine->start) <= strtotime($slotStart) &&
                        strtotime($routine->end) >= strtotime($slotEnd)
                    ) {
                        $timetable[$day][$slot] = $routine;
                    }
                }
            }
        }
        $data = [
            'timetable' => $timetable,
            'times' => $times,
            'promotion_info' => $promotion_info,
            'studentName' => $studentName,
            'joinedDate' => $joinedDate,
            'notices' => $notices,
            'student' => $student,
            'holidays' => $holidays,
        ];
        return view('dashboard.student-dashboard', $data);
    }
}
