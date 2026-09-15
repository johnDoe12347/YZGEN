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
use App\Repositories\HolidayRepository;
use Carbon\Carbon;
use Illuminate\Support\Facades\Auth;

class SubjectTeacherDashboardController extends Controller
{
    use SchoolSession;
    protected $schoolSessionRepository;
    protected $schoolClassRepository;
    protected $userRepository;
    protected $schoolFeesPaymentRepository;
    protected $teacherFeesPaymentRepository;
    protected $roomAssetRepository;
    protected $assignedTeacherRepository;
    public function __construct(UserInterface $userRepository, SchoolSessionInterface $schoolSessionRepository, SchoolClassInterface $schoolClassRepository, SchoolFeesPaymentRepository $schoolFeesPaymentRepository, TeacherFeesPaymentRepository $teacherFeesPaymentRepository, RoomAssetRepository $roomAssetRepository, AssignedTeacherRepository $assignedTeacherRepository)
    {
        $this->userRepository = $userRepository;
        $this->schoolSessionRepository = $schoolSessionRepository;
        $this->schoolClassRepository = $schoolClassRepository;
        $this->schoolFeesPaymentRepository = $schoolFeesPaymentRepository;
        $this->teacherFeesPaymentRepository = $teacherFeesPaymentRepository;
        $this->roomAssetRepository = $roomAssetRepository;
        $this->assignedTeacherRepository = $assignedTeacherRepository;
    }
    public function index(Request $request)
    {
        $user = auth()->user();
        $current_school_session_id = $this->getSchoolCurrentSession();
        $class_id = $request->query('class_id');
        $joinedDate  = $user->created_at->format('j F Y');
        $trc         = $user->trc;
        $teacherName = $user->last_name;
        $school_classes = $this->schoolClassRepository->getClassesBySubjectTeacher($user->id, $current_school_session_id);
        $current_class_id = $class_id ?? ($school_classes->first()->id ?? null);
        $getSubjects = $this->assignedTeacherRepository->getTeacherSubjectsBySession($user->id, $current_school_session_id);
        $noticeRepository = new NoticeRepository();
        $notices = $noticeRepository->showNotices($current_school_session_id,    $current_class_id);
        $holidayRepository = new HolidayRepository();
        $holidays = $holidayRepository->getIsShowOnNoticeHoliday($current_school_session_id);
        $dayMap = [
            1 => 'Monday',
            2 => 'Tuesday',
            3 => 'Wednesday',
            4 => 'Thursday',
            5 => 'Friday',
        ];
        $timetables = Routine::with(['schoolClass', 'course'])
            ->where('session_id', $current_school_session_id)
            ->where('teacher_id', $user->id)
            ->where('class_id', $current_class_id)
            ->orderBy('weekday')
            ->orderBy('start')
            ->get()
            ->map(function ($r) use ($dayMap) {

                $colorMap = [
                    1 => ['warning', 'bg-orange-linear-color'],
                    2 => ['success', 'bg-green-linear-color'],
                    3 => ['primary', 'bg-blue-linear-color'],
                    4 => ['info', 'bg-cyan-linear-color'],
                    5 => ['danger', 'bg-red-linear-color'],
                ];

                [$color, $bg] = $colorMap[$r->weekday] ?? ['secondary', ''];

                return [
                    'grade'    => $r->schoolClass->class_name ?? 'Grade',
                    'chapter'  => $r->course->course_name ?? 'Subject',
                    'time'     => Carbon::parse($r->start)->format('h:i A')
                        . ' - ' .
                        Carbon::parse($r->end)->format('h:i A'),
                    'day'      => $dayMap[$r->weekday] ?? '',
                    'color'    => $color,
                    'bg-color' => $bg,
                ];
            });
        $data = [
            'joinedDate'     => $joinedDate,
            'trc'            => $trc,
            'teacherName'    => $teacherName,
            'school_classes' => $school_classes,
            'getSubjects'    => $getSubjects,
            'notices'        => $notices,
            'timetables'     => $timetables,
            'holidays'       => $holidays,
        ];
        return view('dashboard.subject-teacher-dashboard', $data);
    }
}
