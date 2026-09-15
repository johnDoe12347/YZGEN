<?php

namespace App\Imports;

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
use Illuminate\Support\Facades\DB;
use Maatwebsite\Excel\Concerns\ToCollection;
use PhpOffice\PhpSpreadsheet\Shared\Date;

class StudentsImport implements ToCollection
{
    public $hasError = false;
    public $errors = [];
    protected $validRows = [];

    private function addError($rowNumber, $message)
    {
        $this->hasError = true;
        $this->errors[] = "Row {$rowNumber}: {$message}";
    }

    public function collection(Collection $rows)
    {
        $password = bcrypt(env('DEFAULT_USER_PASSWORD'));
        $role = 'student';

        // remove header
        $rows->shift();

        foreach ($rows as $index => $row) {

            $excelRow = $index + 1;

            try {

                // -------- REQUIRED VALIDATIONS --------
                if (empty($row[1])) {
                    $this->addError($excelRow, 'Name In Myanmar is required');
                    continue;
                }

                if (empty($row[2])) {
                    $this->addError($excelRow, 'Name In English is required');
                    continue;
                }

                if (empty($row[3])) {
                    $this->addError($excelRow, 'Date of Birth is required');
                    continue;
                }

                // -------- DATE FIX --------
                try {
                    if (is_numeric($row[3])) {
                        $dateOfBirth = Date::excelToDateTimeObject($row[3])->format('Y-m-d');
                    } else {
                        $dateOfBirth = date('Y-m-d', strtotime(str_replace('/', '-', $row[3])));
                    }
                } catch (\Exception $e) {
                    $this->addError($excelRow, 'Invalid Date format');
                    continue;
                }

                // -------- CLASS --------
                $class = SchoolClass::where('class_name', trim($row[5]))->first();
                if (!$class) {
                    $this->addError($excelRow, "Grade '{$row[5]}' not found");
                    continue;
                }

                // -------- CITY --------
                $city = City::where('city_name', trim($row[7]))->first();
                if (!$city) {
                    $this->addError($excelRow, "City '{$row[7]}' not found");
                    continue;
                }

                // -------- TOWNSHIP --------
                $town = Township::where('township_name', trim($row[8]))->first();
                if (!$town) {
                    $this->addError($excelRow, "Township '{$row[8]}' not found");
                    continue;
                }

                // -------- SESSION --------
                $currentSessionId = SchoolSession::latest()->first()?->id;
                if (!$currentSessionId) {
                    $this->addError($excelRow, "No active school session");
                    continue;
                }

                  // -------- USERNAME EXISTS CHECK --------
                $existingUser = User::where('username', trim($row[10]))->first();
                if ($existingUser) {
                    $this->addError($excelRow, "Student already exists (Student ID: {$row[10]})");
                    continue;
                }
                
                //Father Phone is empty check
                if (empty($row[15])) {
                    $this->addError($excelRow, "Father Phone is empty '{$row[15]}'" );
                    continue;
                }

                //Mother Phone is empty check
                if (empty($row[19])) {
                    $this->addError($excelRow, "Mother Phone is empty '{$row[19]}'" );
                    continue;
                }

                // -------- STORE VALID ROW --------
                $this->validRows[] = [
                    'first_name' => trim($row[1]),
                    'last_name' => trim($row[2]),
                    'birthday' => $dateOfBirth,
                    'gender' => trim($row[4]),
                    'address' => $row[6],
                    'city_id' => $city->id,
                    'township_id' => $town->id,
                    'school_registered_year' => $row[11],
                    'is_stay_hostel' => ($row[12] === 'Y') ? 1 : 0,
                    'is_take_ferry' => ($row[13] === 'N') ? 0 : 1,
                    'username' => $row[10],
                    'board_reg_no' => $row[9],
                    'id_card_number' => $row[10],
                    'class_id' => $class->id,
                    'session_id' => $currentSessionId,
                    'father_name' => $row[14],
                    'father_phone' => $row[15],
                    'father_nrc' => $row[16],
                    'father_occupation' => $row[17],
                    'mother_name' => $row[18],
                    'mother_phone' => $row[19],
                    'mother_nrc' => $row[20],
                    'mother_occupation' => $row[21],
                ];

            } catch (\Exception $e) {
                Log::error("Validation error: " . $e->getMessage());
                $this->addError($excelRow, "Unexpected error");
            }
        }

        // -------- STOP IF ANY ERROR --------
        if ($this->hasError) {
            return;
        }

        // -------- SAVE ALL DATA (TRANSACTION) --------
        DB::transaction(function () use ($password, $role) {

            foreach ($this->validRows as $data) {


                // create user
                $user = User::create([
                    'first_name' => $data['first_name'],
                    'last_name' => $data['last_name'],
                    'birthday' => $data['birthday'],
                    'gender' => $data['gender'],
                    'address' => $data['address'],
                    'city_id' => $data['city_id'],
                    'township_id' => $data['township_id'],
                    'school_registered_year' => $data['school_registered_year'],
                    'is_stay_hostel' => $data['is_stay_hostel'],
                    'is_take_ferry' => $data['is_take_ferry'],
                    'username' => $data['username'],
                    'password' => $password,
                    'role' => $role,
                ]);

                // academic info
                StudentAcademicInfo::create([
                    'student_id' => $user->id,
                    'board_reg_no' => $data['board_reg_no'],
                ]);

                // promotion
                Promotion::create([
                    'student_id' => $user->id,
                    'id_card_number' => $data['id_card_number'],
                    'class_id' => $data['class_id'],
                    'section_id' => 1,
                    'session_id' => $data['session_id'],
                ]);

                // parent info
                StudentParentInfo::create([
                    'student_id' => $user->id,
                    'father_name' => $data['father_name'],
                    'father_phone' => $data['father_phone'],
                    'nrc_father' => $data['father_nrc'],
                    'father_occupation' => $data['father_occupation'],
                    'mother_name' => $data['mother_name'],
                    'mother_phone' => $data['mother_phone'],
                    'nrc_mother' => $data['mother_nrc'],
                    'mother_occupation' => $data['mother_occupation'],
                ]);
            }
        });
    }
}
