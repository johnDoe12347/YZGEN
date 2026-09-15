<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use App\Interfaces\LeaveRequestInterface;
use App\Models\Promotion;
use App\Models\AssignedTeacher;
use App\Helper\AcademicPeriodsValidator;
use App\Traits\SchoolSession;
use App\Interfaces\SchoolClassInterface;
use Carbon\Carbon;

class LeaveRequestController extends Controller
{
    use SchoolSession;

    protected $repo;
    protected $academicPeriodsValidator;
    protected $schoolClassRepository;

    /* =========================
        CONSTRUCTOR
    ========================= */
    public function __construct(
        LeaveRequestInterface $repo,
        AcademicPeriodsValidator $academicPeriodsValidator,
        SchoolClassInterface $schoolClassRepository
    ) {
        $this->repo = $repo;

        $this->academicPeriodsValidator = $academicPeriodsValidator;

        $this->schoolClassRepository = $schoolClassRepository;
    }

    /* =========================
        LIST
    ========================= */
    public function index(Request $request)
    {
        $user = auth()->user();

        $current_school_session_id = $this->getSchoolCurrentSession();

        /* =========================
            CLASS LIST
        ========================= */
        if ($user->role === 'Teacher') {

            $classes = $this->schoolClassRepository
                ->getClassesByTeacher(
                    $user->id,
                    $current_school_session_id
                );

        } else {

            $classes = $this->schoolClassRepository
                ->getAllBySession(
                    $current_school_session_id
                );

        }

        /* =========================
            LEAVE REQUESTS
        ========================= */
        $leaveRequests = $this->repo->paginate(
            10,
            $user,
            $request
        );

        return view('leaverequests.list', compact(
            'leaveRequests',
            'classes'
        ));
    }

    /* =========================
        CREATE
    ========================= */
    public function create()
    {
        $user = auth()->user();

        $promotion = Promotion::where(
            'student_id',
            $user->id
        )->latest()->first();

        if (!$promotion) {

            return back()->with(
                'error',
                'Class or Section not assigned.'
            );

        }

        $teacher = AssignedTeacher::where(
            'class_id',
            $promotion->class_id
        )
        ->where('is_main_on_class_subject', 1)
        ->first();

        if (!$teacher) {

            return back()->with(
                'error',
                'Class owner teacher not assigned.'
            );

        }

        return view('leaverequests.add', [

            'classOwnerTeacher' => $teacher->teacher,
            'promotion' => $promotion

        ]);
    }

    /* =========================
        STORE
    ========================= */
    public function store(Request $request)
    {
        $request->validate([

            'leave_type' => 'required',

            'leave_day_behavior' => 'required',

            'from_date' => 'required|date',

            'to_date' => 'required|date|after_or_equal:from_date',

            'reason' => 'required',

        ]);

        $user = auth()->user();

        $promotion = Promotion::where(
            'student_id',
            $user->id
        )->latest()->first();

        if (!$promotion) {

            return back()->with(
                'error',
                'Class or Section not assigned.'
            );

        }

        $teacher = AssignedTeacher::where(
            'class_id',
            $promotion->class_id
        )
        ->where('is_main_on_class_subject', 1)
        ->first();

        if (!$teacher) {

            return back()->with(
                'error',
                'Class owner teacher not assigned.'
            );

        }

        $fromDate = Carbon::parse($request->from_date);

        $toDate = Carbon::parse($request->to_date);

        /* =========================
            ACADEMIC PERIOD VALIDATION
        ========================= */

        $isValidFrom = $this->academicPeriodsValidator
            ->IsVaildStartDateEndDateBySchoolSessionId(

                $promotion->session_id,
                $fromDate,
                $fromDate

            );

        $isValidTo = $this->academicPeriodsValidator
            ->IsVaildStartDateEndDateBySchoolSessionId(

                $promotion->session_id,
                $toDate,
                $toDate

            );

        if (!$isValidFrom || !$isValidTo) {

            return back()->with(
                'error',
                'Leave dates must be inside academic period.'
            );

        }

        /* =========================
            SAVE DATA
        ========================= */

        $data = [

            'student_id' => $user->id,

            'teacher_id' => $teacher->teacher_id,

            'class_id' => $promotion->class_id,

            'section_id' => $promotion->section_id,

            'session_id' => $promotion->session_id,

            'leave_type' => $request->leave_type,

            'leave_day_behavior' => $request->leave_day_behavior,

            'from_date' => $fromDate,

            'to_date' => $toDate,

            'reason' => $request->reason,

            'status' => 'Pending',

            'seen' => 0,

        ];

        $this->repo->create($data);

        return redirect()
            ->route('leaverequests.index')
            ->with(
                'success',
                'Leave request submitted successfully.'
            );
    }

    /* =========================
        SHOW
    ========================= */
    public function show($id)
    {
        $leaveRequest = $this->repo->findById($id);

        return view(
            'leaverequests.show',
            compact('leaveRequest')
        );
    }

    /* =========================
        EDIT
    ========================= */
    public function edit($id)
    {
        $leaveRequest = $this->repo->findById($id);

        return view(
            'leaverequests.edit',
            compact('leaveRequest')
        );
    }

    /* =========================
        UPDATE
    ========================= */
    public function update(Request $request, $id)
    {
        $request->validate([
            'leave_type' => 'required',
            'leave_day_behavior' => 'required',
            'from_date' => 'required|date',
            'to_date' => 'required|date|after_or_equal:from_date',
            'reason' => 'required',
        ]);

        $user = auth()->user();

        $leaveRequest = $this->repo->findById($id);

        // ❌ BLOCK UPDATE IF APPROVED / REJECTED
        if ($leaveRequest->status != 'Pending') {
            return back()->with('error', 'You cannot edit approved/rejected request.');
        }

        $data = [
            'leave_type' => $request->leave_type,
            'leave_day_behavior' => $request->leave_day_behavior,
            'from_date' => $request->from_date,
            'to_date' => $request->to_date,
            'reason' => $request->reason,
        ];

        $this->repo->update($id, $data);

        return redirect()
            ->route('leaverequests.index')
            ->with('success', 'Leave request updated successfully.');
    }

    /* =========================
        DELETE
    ========================= */
    public function destroy($id)
    {
        $this->repo->delete($id);

        return redirect()
            ->route('leaverequests.index')
            ->with(
                'success',
                'Deleted successfully.'
            );
    }
}