<?php

namespace App\Http\Controllers;

use App\Models\User;
use App\Models\SchoolClass;
use App\Http\Controllers\Controller;
use Illuminate\Http\Request;
use App\Repositories\StudentAttendanceRepository;
use App\Interfaces\SchoolSessionInterface;
use App\Traits\SchoolSession;
use App\Interfaces\SchoolClassInterface;
use App\Repositories\UserRepository;
use Illuminate\Support\Facades\Validator;

use App\Http\Requests\AttendanceStoreRequest;

class StudentAttendanceController extends Controller
{
    use SchoolSession;
    protected $attendanceRepo;
    protected $schoolSessionRepository;
    protected $schoolClassRepository;
    protected $userRepository;

    public function __construct(StudentAttendanceRepository $attendanceRepo, UserRepository $userRepository, SchoolSessionInterface $schoolSessionRepository, SchoolClassInterface $schoolClassRepository)
    {
        $this->attendanceRepo = $attendanceRepo;
        $this->schoolSessionRepository = $schoolSessionRepository;
        $this->schoolClassRepository = $schoolClassRepository;
        $this->userRepository = $userRepository;
    }

    public function create(Request $request)
    {
        $current_school_session_id = $this->getSchoolCurrentSession();
        $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);
        $students = null;
        if ($request->filled('class_id')) {
            $students = $this->userRepository->getAttendanceStudents($current_school_session_id, $request->class_id);
        }
        return view('studentAttendance.create', [
            'school_classes' => $school_classes,
            'students' => $students,
            'class_id' => $request->class_id,
            'attendanced_date' => now()->toDateString() // default only; Blade will handle selected date
        ]);
    }

    public function store(Request $request)
    {
        try {
            $session_id = $this->getSchoolCurrentSession();
            // Explicitly get JSON-decoded array
            $attendancesInput = $request->json()->all();

            if (!is_array($attendancesInput)) {
                return response()->json(['error' => 'Invalid or empty attendance data.'], 400);
            }
            foreach ($attendancesInput as $attendance) {
                if (!is_array($attendance) || !isset($attendance['student_id'], $attendance['class_id'], $attendance['attendanced_date'])) {
                    return response()->json(['error' => 'Invalid attendance data: missing required fields.'], 400);
                }
                $attendance['session_id'] = $session_id; // Set session_id for each attendance
                $this->attendanceRepo->delete(
                    $attendance['student_id'],
                    $attendance['class_id'],
                    $attendance['attendanced_date'],
                    $session_id
                );
                $this->attendanceRepo->store($attendance);
            }
            return response()->json(['message' => 'Attendance saved successfully!']);
        } catch (\Exception $e) {
            return response()->json(['error' => 'Failed to save attendance: ' . $e->getMessage()], 500);
        }
    }

    public function index(Request $request)
    {
        $current_session_id = $this->getSchoolCurrentSession();
        $school_classes = $this->schoolClassRepository->getAllBySession($current_session_id);
        $attendances = $this->attendanceRepo->getFilteredAttendances(
            $current_session_id,
            $request->class_id,
            $request->date
        );
        return view('studentAttendance.index', compact('attendances', 'school_classes'));
    }

    public function edit($id)
    {
        $attendance = $this->attendanceRepo->findById($id);
        return view('studentAttendance.edit', compact('attendance'));
    }

    public function update(Request $request, $id)
    {
        $validator = Validator::make($request->all(), [
            'status' => 'required|in:present,absent,leave,other',
            'remarks' => 'nullable|string|max:255',
        ]);

        if ($validator->fails()) {
            return redirect()->back()
                ->withErrors($validator)
                ->withInput();
        }
        try {
            $this->attendanceRepo->update($id, $request->only(['status', 'remarks']));
            return redirect()->route('studentAttendance.index')->with('success', 'Attendance updated successfully.');
        } catch (\Exception $e) {
            return back()->with('error', 'Failed to update attendance: ' . $e->getMessage());
        }
    }

    public function destroy($id)
    {
        try {
            $this->attendanceRepo->deleteByAttendanceId($id);
            return redirect()->route('studentAttendance.index')->with('success', 'Attendance deleted successfully.');
        } catch (\Exception $e) {
            return back()->with('error', 'Failed to delete attendance: ' . $e->getMessage());
        }
    }

    public function showAttendanceById($id)
    {
        $attendances = $this->attendanceRepo->findByStudentId($id);
        return view('studentAttendance.show', compact('attendances'));
    }
}
