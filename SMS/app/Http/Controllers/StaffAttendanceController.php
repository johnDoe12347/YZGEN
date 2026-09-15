<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use App\Repositories\StaffAttendanceRepository;
use App\Interfaces\SchoolSessionInterface;
use App\Repositories\UserRepository;
use App\Traits\SchoolSession;
use Illuminate\Support\Facades\Validator;
use App\Helper\AcademicPeriodsValidator;
use App\Models\SchoolLocation;
use App\Models\StaffAttendance;
use Carbon\Carbon;
use Illuminate\Support\Facades\Auth;

class StaffAttendanceController extends Controller
{
    use SchoolSession;

    protected $attendanceRepo;
    protected $schoolSessionRepository;
    protected $userRepository;
    protected $academicPeriodsValidator;

    public function __construct(
        StaffAttendanceRepository $attendanceRepo,
        UserRepository $userRepository,
        SchoolSessionInterface $schoolSessionRepository,
        AcademicPeriodsValidator $academicPeriodsValidator
    ) {
        $this->attendanceRepo = $attendanceRepo;
        $this->userRepository = $userRepository;
        $this->schoolSessionRepository = $schoolSessionRepository;
        $this->academicPeriodsValidator = $academicPeriodsValidator;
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
            $attendancesInput = $request->input('attendances', $request->json()->all());

            foreach ($attendancesInput as $attendance) {
                if (!isset($attendance['staff_id'], $attendance['position'], $attendance['attendanced_date'])) {
                    return response()->json(['error' => 'Missing required fields.'], 400);
                }
                try {
                    $attendanceDate = \Carbon\Carbon::createFromFormat('d/m/Y', $attendance['attendanced_date'])->format('Y-m-d');
                } catch (\Exception $e) {
                    return response()->json(['error' => 'Invalid attendance date format: ' . $attendance['attendanced_date']], 422);
                }

                $attendance['attendanced_date'] = $attendanceDate; 
                $attendance['session_id'] = $session_id;
                $isValidAcademicPeriod = $this->academicPeriodsValidator
                    ->IsVaildStartDateEndDateBySchoolSessionId($session_id, $attendanceDate, $attendanceDate);

                if (!$isValidAcademicPeriod) {
                    return response()->json(['error' => 'Attendance date is outside the academic period.'], 422);
                }
                $this->attendanceRepo->delete(
                    $attendance['staff_id'],
                    $attendance['position'],
                    $attendanceDate,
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
        $date = null;
        if ($request->filled('date')) {
            try {
                $date = \Carbon\Carbon::createFromFormat('d/m/Y', $request->date)->format('Y-m-d');
            } catch (\Exception $e) {
                $date = null; 
            }
        }
        $attendances = $this->attendanceRepo->getFilteredAttendances(
            $session_id,
            $request->position,
            $date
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

    public function showStaffAttendanceById(Request $request, $id)
    {
        $filters = collect(['recorded_date_from', 'recorded_date_to'])
            ->filter(fn ($key) => $request->filled($key))
            ->mapWithKeys(fn ($key) => [
                $key => Carbon::createFromFormat('d/m/Y', $request->$key)->format('Y-m-d')
            ])->toArray();
        $attendances = $this->attendanceRepo
            ->findByStaffId($id, $filters);
        return view('staffAttendance.show', compact('attendances'));
    }

    public function checkinoutlist()
    {
        $current_school_session_id = $this->getSchoolCurrentSession();
        $user = Auth::user();
        $userId = $user->id;
        $attendance=StaffAttendance::where('staff_id', $userId)
        ->where('session_id', $current_school_session_id)
        ->whereDate('attendanced_date', today())
        ->first();

        return view('staffAttendance.checkinout', compact('attendance'));
    }

    public function checkinoutlists()
    {
        $current_school_session_id = $this->getSchoolCurrentSession();

        $user = Auth::user();
        $userId = $user->id;

        $attendances = StaffAttendance::where('staff_id', $userId)
            ->where('session_id', $current_school_session_id)
            ->orderBy('id', 'desc')
            ->paginate(10);

        return view('staffAttendance.checkinoutlist', compact('attendances'));
    }

    private function distance($lat1, $lon1, $lat2, $lon2)
    {
        $earthRadius = 6371000;

        $dLat = deg2rad($lat2 - $lat1);
        $dLon = deg2rad($lon2 - $lon1);

        $a = sin($dLat / 2) * sin($dLat / 2) +
            cos(deg2rad($lat1)) * cos(deg2rad($lat2)) *
            sin($dLon / 2) * sin($dLon / 2);

        $c = 2 * atan2(sqrt($a), sqrt(1 - $a));

        return $earthRadius * $c;
    }

    public function checkIn(Request $request)
    {
        $request->validate([
            'latitude' => 'required',
            'longitude' => 'required',
        ]);

        $current_school_session_id = $this->getSchoolCurrentSession();

        $user = Auth::user();
        $userId = $user->id;

        // Check existing attendance
        $exists = $this->attendanceRepo->todayAttendance($userId);

        if ($exists) {
            return back()->with('error', 'Already checked in today.');
        }

        $school = SchoolLocation::first();

        $distance = $this->distance(
            $request->latitude,
            $request->longitude,
            $school->latitude,
            $school->longitude
        );

        if ($distance > $school->allowed_radius) {
            return back()->with('error', 'You are outside school area.');
        }

        $ygntime = Carbon::now('Asia/Yangon')->format('H:i:s');

        $this->attendanceRepo->createAttendance([
            'staff_id' => $userId,
            'position' => $user->teacher_level,
            'session_id' => $current_school_session_id,
            'attendanced_date' => today(),
            'check_in_time' => $ygntime,
            'check_in_latitude' => $request->latitude,
            'check_in_longitude' => $request->longitude,
            'status' => $ygntime > $school->late_after ? 'Late' : 'Present',
            'out_status' => null,
        ]);

        return back()->with('success', 'Checked in successfully.');
    }

    public function checkOut(Request $request)
    {
        $request->validate([
            'latitude' => 'required',
            'longitude' => 'required',
        ]);

        $user = Auth::user();
        $userId = $user->id;

        $attendance = $this->attendanceRepo->todayAttendance($userId);

        if (!$attendance) {
            return back()->with('error', 'No check-in found.');
        }

        if ($attendance->check_out_time) {
            return back()->with('error', 'Already checked out.');
        }

        $school = SchoolLocation::first();

        $distance = $this->distance(
            $request->latitude,
            $request->longitude,
            $school->latitude,
            $school->longitude
        );

        if ($distance > $school->allowed_radius) {
            return back()->with('error', 'You are outside school area.');
        }

        $ygntime = Carbon::now('Asia/Yangon')->format('H:i:s');

        $this->attendanceRepo->updateAttendance($attendance, [
            'check_out_time' => $ygntime,
            'out_status' => $ygntime < $school->early_out_before  ? 'EarlyOut': 'Present',
            'check_out_latitude' => $request->latitude,
            'check_out_longitude' => $request->longitude,
        ]);

        return back()->with('success', 'Checked out successfully.');
    }

}
