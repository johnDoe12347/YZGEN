<?php

use Illuminate\Support\Facades\Log;
use Carbon\Carbon;
use App\Models\Attendance;
use App\Models\SchoolSession;
use App\Interfaces\UserInterface;
use App\Models\Holiday;
use App\Models\DailyCpr;
use Illuminate\Support\Facades\Schedule;

/**
 * Generic function to run daily schedules
 */
function runDailySchedule(string $taskName, callable $callback)
{
    echo "--- $taskName Started ---\n";

    try {
        $currentSession = SchoolSession::latest()->first();
        if (!$currentSession) {
            Log::warning("$taskName: No active SchoolSession found.");
            echo "Error: No last session found.\n";
            return;
        }

        $today = Carbon::now()->setTimezone('Asia/Yangon')->toDateString();
        $holiday = Holiday::where('holiday_date', $today)
            ->where('session_id', $currentSession->id)
            ->first();

        if ($holiday) {
            Log::info("$taskName skipped: Today is a holiday ({$holiday->name})");
            echo "Skipped: Today is a holiday ({$holiday->name})\n";
            return;
        }

        $callback($currentSession, $today);
    } catch (\Throwable $e) {
        $errorMsg = "$taskName FAILED: " . $e->getMessage();
        echo "\n!!! ERROR !!!\n";
        echo $e->getMessage() . "\n";
        echo "Line: " . $e->getLine() . "\n";
        Log::error($errorMsg);
        Log::error($e->getTraceAsString());
    }
}

/**
 * Attendance Schedule
 */
Schedule::call(function (UserInterface $userRepo) {
    runDailySchedule("Attendance Schedule", function ($currentSession, $today) use ($userRepo) {

        $students = $userRepo->getAllStudentsBySessionId($currentSession->id);
        if ($students->isEmpty()) {
            Log::info("Attendance Schedule: No students found for session ID " . $currentSession->id);
            echo "Warning: No students found.\n";
            return;
        }

        echo "Processing " . $students->count() . " students...\n";

        $attendanceData = [];
        $yangonDate = Carbon::now()->setTimezone('Asia/Yangon')->setTime(10, 0, 0)->toDateTimeString();
        $createdAt = Carbon::now();

        foreach ($students as $student) {
            if (!isset($student->student_id) || !isset($student->class_id)) {
                Log::warning("Skipped a student record due to missing ID.", (array)$student);
                continue;
            }

            $attendanceData[] = [
                'student_id'       => $student->student_id,
                'class_id'         => $student->class_id,
                'session_id'       => $student->session_id,
                'section_id'       => $student->section_id,
                'status'           => 'present',
                'attendanced_date' => $yangonDate,
                'created_at'       => $createdAt,
                'updated_at'       => $createdAt,
            ];
        }

        if (!empty($attendanceData)) {
            Attendance::insert($attendanceData);
            $msg = "Success: Inserted " . count($attendanceData) . " attendance records for Date: $yangonDate";
            Log::info($msg);
            echo $msg . "\n";
        }
    });
})->dailyAt('10:00')->timezone('Asia/Yangon');

/**
 * Daily 5C's Schedule
 */
Schedule::call(function (UserInterface $userRepo) {
    runDailySchedule("Daily 5C's Schedule", function ($currentSession, $today) use ($userRepo) {

        $students = $userRepo->getAllStudentsBySessionId($currentSession->id);
        if ($students->isEmpty()) {
            Log::info("Daily 5C's Schedule: No students found for session ID " . $currentSession->id);
            echo "Warning: No students found.\n";
            return;
        }

        echo "Processing " . $students->count() . " students...\n";

        $dailycprData = [];
        $yangonDate = Carbon::now()->setTimezone('Asia/Yangon')->setTime(11, 0, 0)->toDateTimeString();
        $createdAt = Carbon::now();

        foreach ($students as $student) {
            if (!isset($student->student_id) || !isset($student->class_id)) {
                Log::warning("Skipped a student record due to missing ID.", (array)$student);
                continue;
            }
            $assessments = [1, 2, 3, 4, 5];
            $defaultGrade = 'B';            // Auto-generated grade

            foreach ($assessments as $assessmentId) {
                $dailycprData[] = [
                    'student_id' => $student->student_id,
                    'class_id' => $student->class_id,
                    'assessment_criteria_id' => $assessmentId,
                    'status' => 'SUBMITTED',
                    'grade' => $defaultGrade,
                    'recorded_at' => $yangonDate,
                    'coursed_teacher_id' => 1, // System User
                    'reviewed_teacher_id' => 0,
                    'created_at' => $createdAt,
                    'updated_at' => $createdAt,
                ];
            }
        }

        if (!empty($dailycprData)) {
            DailyCpr::insert($dailycprData);
            $msg = "Success: Inserted " . count($dailycprData) . " daily CPR records for Date: $yangonDate";
            Log::info($msg);
            echo $msg . "\n";
        }
    });
})->dailyAt('11:00')->timezone('Asia/Yangon');
