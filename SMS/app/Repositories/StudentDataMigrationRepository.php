<?php

namespace App\Repositories;

use App\Models\City;
use App\Models\Promotion;
use App\Models\SchoolClass;
use App\Models\SchoolSession;
use App\Models\StudentAcademicInfo;
use App\Models\StudentParentInfo;
use App\Models\Township;
use App\Models\User;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\Date as FacadesDate;
use Maatwebsite\Excel\Concerns\ToCollection;
use PhpOffice\PhpSpreadsheet\Shared\Date;

class StudentDataMigrationRepository implements ToCollection
{
    public $errors = [];

    public function collection(Collection $rows)
    {
        // Remove the header row
        $rows->shift();

        foreach ($rows as $index => $row) {

            $rowNo = $index + 2; // Real Excel row number

            try {

                // ------------------------------------------
                // REQUIRED FIELD VALIDATION
                // ------------------------------------------
                if (empty($row[0])) {
                    $this->errors[] = "Row $rowNo: NameInMyanmar is required.";
                    continue;
                }
                if (empty($row[1])) {
                    $this->errors[] = "Row $rowNo: NameInEnglish is required.";
                    continue;
                }
                if (empty($row[2])) {
                    $this->errors[] = "Row $rowNo: DateOfBirth is required.";
                    continue;
                }
                if (empty($row[3])) {
                    $this->errors[] = "Row $rowNo: Gender is required.";
                    continue;
                }

                // ------------------------------------------
                // FIX DATE: SUPPORT EXCEL NUMERIC DATES + TEXT DATES
                // ------------------------------------------
                try {
                    if (is_numeric($row[2])) {
                        // Convert Excel numeric date
                        $dateOfBirth = Date::excelToDateTimeObject($row[2])->format('Y-m-d');
                    } else {
                        // Text date
                        $dateOfBirth = date('Y-m-d', strtotime(str_replace('/', '-', $row[2])));
                    }
                } catch (\Exception $e) {
                    $this->errors[] = "Row $rowNo: Invalid DateOfBirth format.";
                    continue;
                }

                // ------------------------------------------
                // LOOKUP DB RECORDS
                // ------------------------------------------
                $city = City::where('city_name', trim($row[6]))->first();
                if (!$city) {
                    $this->errors[] = "Row $rowNo: City '{$row[6]}' not found.";
                    continue;
                }

                $town = Township::where('township_name', trim($row[7]))->first();
                if (!$town) {
                    $this->errors[] = "Row $rowNo: Township '{$row[7]}' not found.";
                    continue;
                }

                $class = SchoolClass::where('class_name', trim($row[4]))->first();
                if (!$class) {
                    $this->errors[] = "Row $rowNo: Grade '{$row[4]}' not found.";
                    continue;
                }

                $currentSessionId = SchoolSession::latest()->first()?->id;
                if (!$currentSessionId) {
                    $this->errors[] = "Row $rowNo: No active school session available.";
                    continue;
                }

                // ------------------------------------------
                // SAVE USER (STUDENT)
                // ------------------------------------------
                $user = User::create([
                    'first_name' => trim($row[0]),
                    'last_name' => trim($row[1]),
                    'birthday' => $dateOfBirth,
                    'gender' => trim($row[3]),
                    'address' => $row[5] ?? null,
                    'city_id' => $city->id,
                    'township_id' => $town->id,
                    'school_registered_year' => $row[10] ?? null,
                    'is_stay_hostel' => $row[11] ?? 0,
                    'is_take_ferry' => $row[12] ?? 0,
                    'username' => trim($row[1]),
                    'password' => bcrypt('student123'),
                    'role' => 'student',
                ]);

                // ------------------------------------------
                // STUDENT ACADEMIC INFO
                // ------------------------------------------
                StudentAcademicInfo::create([
                    'student_id' => $user->id,
                    'board_reg_no' => $row[8] ?? null,
                ]);

                // ------------------------------------------
                // PROMOTION (GRADE INFO)
                // ------------------------------------------
                Promotion::create([
                    'student_id' => $user->id,
                    'id_card_number' => $row[9] ?? null,
                    'class_id' => $class->id,
                    'section_id' => 1,
                    'session_id' => $currentSessionId,
                ]);

                // ------------------------------------------
                // PARENT INFO
                // ------------------------------------------
                StudentParentInfo::create([
                    'student_id' => $user->id,
                    'father_name' => $row[13] ?? null,
                    'father_phone' => $row[14] ?? null,
                    'nrc_father' => $row[15] ?? null,
                    'father_occupation' => $row[16] ?? null,
                    'mother_name' => $row[17] ?? null,
                    'mother_phone' => $row[18] ?? null,
                    'nrc_mother' => $row[19] ?? null,
                    'mother_occupation' => $row[20] ?? null,
                ]);
            } catch (\Exception $e) {

                // Log error for debugging
                Log::error("Import Error (Row $rowNo): " . $e->getMessage());

                // Show user-friendly message
                $this->errors[] = "Row $rowNo failed: " . $e->getMessage();
                continue;
            }
        }
    }
}
