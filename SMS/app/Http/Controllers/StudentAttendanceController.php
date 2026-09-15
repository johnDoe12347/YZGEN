<?php

namespace App\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\Request;
use App\Repositories\StudentAttendanceRepository;
use App\Interfaces\SchoolSessionInterface;
use App\Traits\SchoolSession;
use App\Interfaces\SchoolClassInterface;
use App\Repositories\UserRepository;
use Illuminate\Support\Facades\Validator;
use App\Helper\AcademicPeriodsValidator;
use App\Imports\StudentAttendanceDataImport;
use App\Imports\StudentAttendanceImport;
use App\Interfaces\SectionInterface;
use Carbon\Carbon;
use Maatwebsite\Excel\Facades\Excel;

class StudentAttendanceController extends Controller
{
    use SchoolSession;
    protected $attendanceRepo;
    protected $schoolSessionRepository;
    protected $schoolClassRepository;
    protected $userRepository;
    protected $academicPeriodsValidator;
    protected $schoolSectionRepository;

    public function __construct(
        StudentAttendanceRepository $attendanceRepo,
        UserRepository $userRepository,
        SchoolSessionInterface $schoolSessionRepository,
        SchoolClassInterface $schoolClassRepository,
        AcademicPeriodsValidator $academicPeriodsValidator,
        SectionInterface $schoolSectionRepository
    ) {
        $this->attendanceRepo = $attendanceRepo;
        $this->schoolSessionRepository = $schoolSessionRepository;
        $this->schoolClassRepository = $schoolClassRepository;
        $this->userRepository = $userRepository;
        $this->academicPeriodsValidator = $academicPeriodsValidator;
        $this->schoolSectionRepository = $schoolSectionRepository;
    }

    public function create(Request $request)
    {
        $user = auth()->user();
        $current_school_session_id = $this->getSchoolCurrentSession();
        if ($user->role === 'Teacher') {
            $school_classes = $this->schoolClassRepository->getClassesByTeacher($user->id, $current_school_session_id);
        } else {
            $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);
        }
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
            $attendancesInput = $request->input('attendances');
            if (!is_array($attendancesInput) || empty($attendancesInput)) {
                return response()->json([
                    'error' => 'Invalid or empty attendance data.'
                ], 422);
            }

            foreach ($attendancesInput as $attendance) {
                if (!isset($attendance['student_id'], $attendance['class_id'], $attendance['status'], $attendance['attendanced_date'])) {
                    return response()->json(['error' => 'Missing required attendance fields.'], 422);
                }
                try {
                    $attendanceDate = Carbon::createFromFormat('d/m/Y', $attendance['attendanced_date'])->format('Y-m-d');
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
                // Delete existing attendance for this student, class, date, session
                $this->attendanceRepo->delete(
                    $attendance['student_id'],
                    $attendance['class_id'],
                    $attendanceDate,
                    $session_id,
                    $attendance['section_id']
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
        $user = auth()->user();
        $current_session_id = $this->getSchoolCurrentSession();
        $date = null;
        $status = $request->query('status');
        $class_id = $request->query('class_id', 0);
        $section_id = $request->query('section_id', 0);
        //accept BOTH dashboard & index filter
        $rawDate = $request->get('attendance-date') ?? $request->get('date');
        if ($rawDate) {
            try {
                $date =  Carbon::createFromFormat('d/m/Y', $rawDate)->format('Y-m-d');
            } catch (\Exception $e) {
                $date = null;
            }
        }
        if ($user->role === 'Teacher') {
            $school_classes = $this->schoolClassRepository->getClassesByTeacher($user->id, $current_session_id);
            $sectionByClass = $this->schoolSectionRepository->getAllByClassId($class_id);
            $attendances = $this->attendanceRepo->getFilteredAttendancesByTeacher($user->id,$current_session_id, $request->class_id,$date,$status
            );
        } else {
            $school_classes = $this->schoolClassRepository->getAllBySession($current_session_id);
            $sectionByClass = $this->schoolSectionRepository->getAllByClassId($class_id);
            // All attendances for admin/other roles
            $attendances = $this->attendanceRepo->getFilteredAttendances($current_session_id,$class_id, $date,$status, $section_id
            );
        }

        return view('studentAttendance.index', compact('attendances', 'school_classes', 'sectionByClass'));
    }

    public function edit($id)
    {
        $attendance = $this->attendanceRepo->findById($id);
        return view('studentAttendance.edit', compact('attendance'));
    }

    public function update(Request $request, $id)
    {
        $validator = Validator::make($request->all(), [
            'status' => 'required|in:present,fulldayabsent,halfdayabsent,other',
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

    public function showAttendanceById(Request $request, $id)
    {
        $filters = collect(['recorded_date_from', 'recorded_date_to'])
            ->filter(fn($key) => $request->filled($key))
            ->mapWithKeys(fn($key) => [
                $key => Carbon::createFromFormat('d/m/Y', $request->$key)->format('Y-m-d')
            ])->toArray();

        $attendances = $this->attendanceRepo
            ->findByStudentId($id, $filters);

        return view('studentAttendance.show', compact('attendances'));
    }

    // Student Attendance Data Migration
    public function attendanceDataMigration()
    {
        return view('fingerprintattendancemigrations.fingerprintattendancemigrate');
    }

    public function downloadFingerprintAttendanceTemplate()
    {
        $filePath = public_path('datamigration/fingerprintattendance/FingerPrintAttendances.xlsx');
        if (file_exists($filePath)) {
            return response()->download($filePath);
        } else {
            return back()->with('error', 'Excel file not found.');
        }

        return response()->download($filePath,'FingerPrintAttendances.xlsx');
    }

    public function importFingerprintAttendanceData(Request $request)
    {
        $request->validate([
            'import_file' => 'required|mimes:xlsx,xls,csv'
        ]);

        $import = new StudentAttendanceDataImport($this->attendanceRepo);

         try {
            Excel::import($import, $request->file('import_file'));
            // If some rows failed, show errors
            if (!empty($import->errors)) {
                return back()->with('import_errors', $import->errors);
            }

            return back()->with('success', 'Student Attendance imported successfully!');
        } catch (\Exception $e) {
            return back()->withErrors([
                'import_file' => 'Import failed: ' . $e->getMessage()
            ]);
        }
    }
}
