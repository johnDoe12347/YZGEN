<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use App\Interfaces\MessageBoxInterface;
use App\Models\User;
use App\Models\AssignedTeacher;
use App\Models\Promotion;
use App\Helper\AcademicPeriodsValidator;
use Carbon\Carbon;
use App\Repositories\StudentAttendanceRepository;

class MessageBoxController extends Controller
{
    protected $repo;
    protected $academicPeriodsValidator;
    protected $studentAttendanceRepository;

    public function __construct(
        MessageBoxInterface $repo,
        AcademicPeriodsValidator $academicPeriodsValidator,
        StudentAttendanceRepository $studentAttendanceRepository
    ) {
        $this->repo = $repo;
        $this->academicPeriodsValidator = $academicPeriodsValidator;
        $this->studentAttendanceRepository = $studentAttendanceRepository;
    }

    public function index(Request $request)
    {
        $user = auth()->user();
        $messages = $this->repo->getAll(10, $user, $request);

        return view('messagebox.list', compact('messages'));
    }

    public function create()
    {
        $user = auth()->user();

        $promotion = Promotion::where('student_id', $user->id)->latest()->first();
        $classId = $promotion?->class_id;

        $teachers = AssignedTeacher::with('teacher')
            ->where('class_id', $classId)
            ->get()
            ->pluck('teacher');

        return view('messagebox.add', compact('teachers'));
    }

    public function store(Request $request)
    {
        $request->validate([
            'receiver_type' => 'required',
            'message' => 'required',
            'requested_date' => 'nullable',
            'requested_status' => 'nullable|in:HalfDay,FullDay'
        ]);

        $user = auth()->user();

        $promotion = Promotion::where('student_id', $user->id)->latest()->first();

        if (!$promotion) {
            return back()->with('error', 'Class not found.');
        }

        $data = $request->all();

        $data['sender_id'] = $user->id;
        $data['sender_type'] = $user->role;
        $data['session_id'] = $promotion->session_id;
        $data['class_id'] = $promotion->class_id;
        $data['status'] = 'Open';

        if ($request->receiver_type == 'LeaveRequest') {

            if (!$request->requested_date) {
                return back()->with('error', 'Requested date is required.');
            }

            $requestedDate = $this->convertDate($request->requested_date);

            $isValid = $this->academicPeriodsValidator
                ->IsVaildStartDateEndDateBySchoolSessionId(
                    $promotion->session_id,
                    $requestedDate,
                    $requestedDate
                );

            if (!$isValid) {
                return back()->with('error', 'Leave must be inside Academic Period.');
            }

            $teacher = AssignedTeacher::where('class_id', $promotion->class_id)
                ->where('is_main_on_class_subject', 1)
                ->first();

            if (!$teacher) {
                return back()->with('error', 'Class owner teacher not found.');
            }

            $data['receiver_id'] = $teacher->teacher_id;
        }

        if ($request->hasFile('payment_img')) {

            $file = $request->file('payment_img');
            $filename = time() . '_' . $file->getClientOriginalName();

            $folderPath = public_path('upload/schoolfeespayment');

            if (!file_exists($folderPath)) {
                mkdir($folderPath, 0777, true);
            }

            $file->move($folderPath, $filename);

            $data['school_fees_payment_img_url'] =
                'upload/schoolfeespayment/' . $filename;
        }

        $this->repo->create($data);

        return redirect()
            ->route('messagebox.index')
            ->with('success', 'Message created successfully');
    }

    public function show($id)
    {
        $message = $this->repo->getById($id);
        $user = auth()->user();

        if ($user->role == 'Student' && $message->sender_id != $user->id) {
            abort(403);
        }

        if ($user->role == 'Teacher') {
            if (
                $message->receiver_type != 'General' &&
                $message->receiver_id != $user->id
            ) {
                abort(403);
            }
        }

        if ($message->status == 'Open') {
            $this->repo->markAsSeen($id);
            $message = $this->repo->getById($id);
        }

        return view('messagebox.show', compact('message'));
    }

    public function edit($id)
    {
        $message = $this->repo->getById($id);
        $user = auth()->user();

        if (
            $user->role == 'Admin'
            || optional($user->roleDetail)->is_system_admin
        ) {

            $teachers = \App\Models\User::where('role', 'Teacher')->get();

            return view('messagebox.edit', compact('message', 'teachers'));
        }

        if ($user->role == 'Student') {

            $canEdit =
                empty($message->comments)
                || $message->comments == '-';

            if (!$canEdit) {
                return redirect()
                    ->route('messagebox.index')
                    ->with('error', 'You cannot edit this message.');
            }

            $teachers = \App\Models\User::where('role', 'Teacher')->get();

            return view('messagebox.edit', compact('message', 'teachers'));
        }

        abort(403);
    }
    public function update(Request $request, $id)
    {
        $user = auth()->user();
        $message = $this->repo->getById($id);

        if (
            $user->role == 'Admin'
            || optional($user->roleDetail)->is_system_admin
        ) {
            // allowed
        }

        elseif ($user->role == 'Student') {

            if ($message->sender_id != $user->id) {
                abort(403, 'You cannot edit this message');
            }
        }

        elseif ($user->role == 'Teacher') {

            if ($message->receiver_id != $user->id && $message->receiver_type != 'General') {
                abort(403, 'Not allowed');
            }
        }

        else {
            abort(403);
        }

        $data = $request->all();

        if (!empty($data['requested_date'])) {
            $data['requested_date'] = \Carbon\Carbon::createFromFormat('d/m/Y', $data['requested_date'])
                ->format('Y-m-d');
        }

        $this->repo->update($id, $data);

        return redirect()
            ->route('messagebox.index')
            ->with('success', 'Message updated successfully');
    }

    public function destroy($id)
    {
        $user = auth()->user();
        $message = $this->repo->getById($id);

        if (
            $user->role == 'Admin'
            || optional($user->roleDetail)->is_system_admin
        ) {
            // allowed
        }

        elseif ($user->role == 'Student') {

            if ($message->sender_id != $user->id) {
                abort(403, 'You cannot delete this message');
            }

            if (!empty($message->comments) && $message->comments != '-') {
                abort(403, 'Cannot delete after it is processed');
            }
        }

        elseif ($user->role == 'Teacher') {

            if ($message->receiver_id != $user->id && $message->receiver_type != 'General') {
                abort(403, 'Not allowed');
            }
        }

        else {
            abort(403);
        }

        $this->repo->delete($id);

        return redirect()
            ->route('messagebox.index')
            ->with('success', 'Message deleted successfully');
    }

    public function saveComment(Request $request, $id)
    {
        $request->validate([
            'comments' => 'nullable|string'
        ]);

        $message = $this->repo->getById($id);

        if (!$message) {
            return response()->json([
                'success' => false,
                'message' => 'Message not found'
            ], 404);
        }

        $message->comments = $request->comments ?? null;
        $message->updated_at = now();
        $message->save();

        if ($message->receiver_type == 'LeaveRequest' && $message->requested_date) {

            $requestedDate = $this->convertDate($message->requested_date);

            $attendanceStatus =
                $message->requested_status == 'HalfDay'
                    ? 'halfdayabsent'
                    : 'fulldayabsent';

            $promotion = Promotion::where('student_id', $message->sender_id)
                ->where('session_id', $message->session_id)
                ->latest()
                ->first();

            $sectionId = $promotion?->section_id;

            $this->studentAttendanceRepository->delete(
                $message->sender_id,
                $message->class_id,
                $requestedDate,
                $message->session_id,
                $sectionId
            );

            $this->studentAttendanceRepository->store([
                'student_id' => $message->sender_id,
                'class_id' => $message->class_id,
                'section_id' => $sectionId,
                'session_id' => $message->session_id,
                'status' => $attendanceStatus,
                'remarks' => $message->comments,
                'attendanced_date' => $requestedDate
            ]);
        }

        return response()->json(['success' => true]);
    }

    private function convertDate($date)
    {
        if (!$date) return null;

        try {
            return Carbon::createFromFormat('d/m/Y', $date)->format('Y-m-d');
        } catch (\Exception $e) {
            return Carbon::parse($date)->format('Y-m-d');
        }
    }
}