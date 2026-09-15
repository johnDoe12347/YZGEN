<?php

namespace App\Imports;

use App\Models\Promotion;
use App\Models\User;
use App\Models\SchoolClass;
use App\Models\SchoolSession;
use App\Models\Section;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\Log;
use Maatwebsite\Excel\Concerns\ToCollection;
use PhpOffice\PhpSpreadsheet\Shared\Date;
use App\Models\Attendance;

class StudentAttendanceDataImport implements ToCollection
{
    public $errors = [];

    public function collection(Collection $rows)
    {
        // Remove header row
        $rows->shift();

        $currentSessionId = SchoolSession::latest()->first()?->id;
        if (!$currentSessionId) {
            $this->errors[] = "No active school session found.";
            return;
        }

        foreach ($rows as $index => $row) {

            try {

                if (empty($row[1])) {
                    $this->errors[] = "Student ID required at row " . ($index + 2);
                    continue;
                }

                if (empty($row[3])) {
                    $this->errors[] = "Class required at row " . ($index + 2);
                    continue;
                }

                if (empty($row[5])) {
                    $this->errors[] = "Attendance Time required at row " . ($index + 2);
                    continue;
                }

                $studentId = trim($row[1]);
                $className = trim($row[3]);
                $sectionName = trim($row[4]);
                $remarks = $row[6] ?? null;

                $promotion = Promotion::where('id_card_number', $studentId)->first();

                if (!$promotion) {
                    $this->errors[] = "Student ID '{$studentId}' not found at row " . ($index + 2);
                    continue;
                }

                $student = User::where('id', $promotion->student_id)
                    ->where('role', 'Student')
                    ->first();

                if (!$student) {
                    $this->errors[] = "Student record not found.";
                    continue;
                }

                $class = SchoolClass::where('class_name', $className)->first();

                if (!$class) {
                    $this->errors[] = "Class '{$className}' not found at row " . ($index + 2);
                    continue;
                }

                $sectionId = null;

                if (!empty($sectionName)) {
                    $section = Section::where('section_name', $sectionName)->first();
                    $sectionId = $section?->id;
                }

                $attendanceRaw = $row[5];

                if (is_numeric($attendanceRaw)) {
                    $attendanceDate = Date::excelToDateTimeObject($attendanceRaw);
                } else {
                    $attendanceDate = new \DateTime($attendanceRaw);
                }

                $attendanceDateOnly = $attendanceDate->format('Y-m-d');

                $status = 'Present';

                Attendance::where('student_id', $student->id)
                    ->whereDate('attendanced_date', $attendanceDateOnly)
                    ->where('session_id', $currentSessionId)
                    ->delete();

                Attendance::create([
                    'class_id' => $class->id,
                    'student_id' => $student->id,
                    'status' => $status,
                    'session_id' => $currentSessionId,
                    'remarks' => $remarks,
                    'attendanced_date' => $attendanceDate,
                    'section_id' => $sectionId,
                ]);

            } catch (\Exception $e) {

                Log::error("Attendance Import Error: " . $e->getMessage());

                $this->errors[] = "Row " . ($index + 2) . " failed.";
                continue;
            }
        }
    }
}