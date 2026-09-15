<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use App\Repositories\StaffAttendanceRepository;
use App\Interfaces\SchoolSessionInterface;
use App\Repositories\UserRepository;
use App\Traits\SchoolSession;
use Illuminate\Support\Facades\Validator;

class StaffAttendanceController extends Controller
{
    use SchoolSession;

    protected $attendanceRepo;
    protected $schoolSessionRepository;
    protected $userRepository;

    public function __construct(
        StaffAttendanceRepository $attendanceRepo,
        UserRepository $userRepository,
        SchoolSessionInterface $schoolSessionRepository
    ) {
        $this->attendanceRepo = $attendanceRepo;
        $this->userRepository = $userRepository;
        $this->schoolSessionRepository = $schoolSessionRepository;
    }

    public function create(Request $request)
    {
        $session_id = $this->getSchoolCurrentSession();
        $positions = $this->userRepository->getAllPositions(); 
        $staffs = null;

        if ($request->filled('position')) {
            $staffs = $this->userRepository->getStaffByPosition($session_id, $request->position);
        }

        return view('staffAttendance.create', [
            'positions' => $positions,
            'staffs' => $staffs,
            'position' => $request->position,
            'attendanced_date' => now()->toDateString()
        ]);
    }

    public function store(Request $request)
    {
        try {
            $session_id = $this->getSchoolCurrentSession();
            $attendances = $request->json()->all();

            foreach ($attendances as $attendance) {
                if (!isset($attendance['staff_id'], $attendance['position'], $attendance['attendanced_date'])) {
                    return response()->json(['error' => 'Missing required fields.'], 400);
                }

                $attendance['session_id'] = $session_id;
                $this->attendanceRepo->delete(
                    $attendance['staff_id'],
                    $attendance['position'],
                    $attendance['attendanced_date'],
                    $session_id
                );
                $this->attendanceRepo->store($attendance);
            }

            return response()->json(['message' => 'Staff attendance saved successfully!']);
        } catch (\Exception $e) {
            return response()->json(['error' => 'Failed to save staff attendance: ' . $e->getMessage()], 500);
        }
    }

    public function index(Request $request)
    {
        $session_id = $this->getSchoolCurrentSession();
        $positions = $this->userRepository->getAllPositions();
        $attendances = $this->attendanceRepo->getFilteredAttendances(
            $session_id,
            $request->position,
            $request->date
        );

        return view('staffAttendance.index', compact('attendances', 'positions'));
    }

    public function edit($id)
    {
        $attendance = $this->attendanceRepo->findById($id);
        return view('staffAttendance.edit', compact('attendance'));
    }

    public function update(Request $request, $id)
    {
        $validator = Validator::make($request->all(), [
            'status' => 'required|in:present,absent,leave,other',
            'remarks' => 'nullable|string|max:255',
        ]);

        if ($validator->fails()) {
            return redirect()->back()->withErrors($validator)->withInput();
        }

        try {
            $this->attendanceRepo->update($id, $request->only(['status', 'remarks']));
            return redirect()->route('staffAttendance.index')->with('success', 'Staff attendance updated successfully.');
        } catch (\Exception $e) {
            return back()->with('error', 'Update failed: ' . $e->getMessage());
        }
    }

    public function destroy($id)
    {
        try {
            $this->attendanceRepo->deleteByAttendanceId($id);
            return redirect()->route('staffAttendance.index')->with('success', 'Staff attendance deleted.');
        } catch (\Exception $e) {
            return back()->with('error', 'Delete failed: ' . $e->getMessage());
        }
    }

    public function showStaffAttendanceById($id)
{
    $attendances = $this->attendanceRepo->findByStaffId($id);
    return view('staffAttendance.show', compact('attendances'));
}
}
