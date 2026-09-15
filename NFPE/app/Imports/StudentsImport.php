<?php

namespace App\Imports;

use App\Models\Distinct;
use App\Models\Promotion;
use App\Models\RegionState;
use App\Models\SchoolInfo;
use App\Models\SchoolSession;
use App\Models\StudentParentInfo;
use App\Models\Students;
use App\Models\Township;
use Carbon\Carbon;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Collection;
use Maatwebsite\Excel\Concerns\ToCollection;
use PhpOffice\PhpSpreadsheet\Shared\Date;
use Illuminate\Support\Facades\DB;

class StudentsImport implements ToCollection
{
    public $hasError = false;
    public $errorMessage = [];
    protected $validRows = []; // Store validated rows for insert
    private function addError(int $row, int $studentRow, string $column, string $message): void
    {
        $this->hasError = true;
        $this->errorMessage[] = "Row {$row} (Student No. {$studentRow}), Column {$column}: {$message}";
    }
    private function addErrorDuplicate(int $row, int $studentRow, string $column, string $message): void
    {
        $this->hasError = true;
        $this->errorMessage[] = "Row {$row} (Student No. {$studentRow}), {$column} {$message}";
    }
    public function collection(Collection $rows)
    {
        $student_name = $nrc = $dateOfBirth = $gender = $level = $region_state_id = $distinct_id = $township_id = $school_info_id = $address = $father_name = $mother_name = null;
        // Remove the header row
        $rows->shift();
        foreach ($rows as $index => $row) {
            $excelRow = $index + 2;
            $studentRow = $row[0];
            try {
                //Check The Data Validation even if the records are correct but some fields are missing 
                $student_number = ($row[0]);
                $student_name = trim($row[1]);
                $nrc = trim($row[2]);
                $dob = $row[3];
                $gender = trim($row[4]);
                $level = trim($row[5]);
                $organization_name = trim($row[6]);
                $regionState = trim($row[7]);
                $distinct = trim($row[8]);
                $township = trim($row[9]);
                $school = trim($row[10]);
                $father_name = trim($row[11]);
                $mother_name = trim($row[12]);
                $address = trim($row[13]);
                $last_attended_school_name = trim($row[14]);
                $last_attended_school_township = trim($row[15]);
                $last_attended_school_grade = trim($row[16]);
                $last_attended_school_year = trim($row[17]);
                // dd($dob, $student_name);

                // Required validations
                if ($student_number === '') {
                    $this->addError($excelRow, $studentRow, 'Student Number', 'Student number is required');
                }
                if ($student_name === '') {
                    $this->addError($excelRow, $studentRow, 'Student Name', 'Student name is required');
                }
                if (empty($dob)) {
                    $this->addError($excelRow, $studentRow, 'Date of Birth', 'Date of birth is required');
                }
                if ($father_name === '') {
                    $this->addError($excelRow, $studentRow, 'Father Name', 'Father name is required');
                }
                if ($address === '') {
                    $this->addError($excelRow, $studentRow, 'Address', 'Address is required');
                }
                $allGenders = ['ကျား', 'မ', 'ကိုရင်', 'သီလရှင်'];
                if (!in_array($gender, $allGenders)) {
                    $this->addError($excelRow, $studentRow, 'Gender', 'Invalid gender value');
                }
                $allLevels = ['Level-1', 'Level-2', 'Level-3'];
                if (!in_array($level, $allLevels)) {
                    $this->addError($excelRow, $studentRow, 'Level', 'Invalid level');
                }
                $region = RegionState::where('region_state_name', trim($regionState))->first();
                $township_data = Township::where('township_name', trim($township))->first();
                $distinct_data = Distinct::where('distinct_name', trim($distinct))->first();
                if (!$region) {
                    $this->addError($excelRow, $studentRow, 'Region/State', 'Invalid region/state');
                }
                $region_state_id = $region->id;

                if (!$distinct_data) {
                    $this->addError($excelRow, $studentRow, 'District', 'Invalid distinct');
                }
                $distinct_id = $distinct_data->id;

                if (!$township_data) {
                    $this->addError($excelRow, $studentRow, 'Township', 'Invalid township');
                }
                $township_id = $township_data->id;
                $township_distinct_id = $township_data->distinct_id;
                $distinct_region_id = $distinct_data->regions_state_id;
                if ($distinct_region_id !== $region_state_id) {
                    $this->addError($excelRow, $studentRow, 'Distinct', 'Distinct does not match with region/state.');
                }
                if ($township_distinct_id !== $distinct_id) {
                    $this->addError($excelRow, $studentRow, 'Township', 'Township does not match with distinct.');
                }
                $school_info = SchoolInfo::where('school_name', trim($school))->where('township_id', $township_id)->where('distinct_id', $distinct_id)->first();
                if (!$school_info) {
                    $this->addError($excelRow, $studentRow, 'Camp Name', 'Camp name does not found in township lists.');
                }
                if ($school_info->school_organization !== $organization_name) {
                    $this->addError($excelRow, $studentRow, 'Organization', 'Organization name does not match with camp.');
                }
                // FIX DATE: SUPPORT EXCEL NUMERIC DATES + TEXT DATES
                try {
                    if (is_numeric($dob)) {
                        $dateOfBirth = Date::excelToDateTimeObject($dob)->format('Y-m-d');
                    } else {
                        $dateOfBirth = date('Y-m-d', strtotime(str_replace('/', '-', $dob)));
                    }
                } catch (\Exception $e) {
                    $this->addError($excelRow, $studentRow, 'Date of Birth', 'Invalid date format');
                    continue;
                }
                // dd($dateOfBirth);
                // $existingStudent = Students::where('student_number', $student_number)->first();
                $existingStudent = Students::where('student_name', $student_name)
                    ->where('dob', Carbon::parse($dateOfBirth))
                    ->whereHas('parentInfo', function ($query) use ($father_name) {
                        $query->where('father_name', $father_name);
                    })
                    ->first();
                // dd($existingStudent);

                if ($existingStudent) {
                    $this->addErrorDuplicate(
                        $excelRow,
                        $studentRow,
                        '',
                        'This student is already registered because student name, date of birth and father name are the same.'
                    );
                }
                $latestSessionId = SchoolSession::where('is_current_year', 1)->first()->id;
                // ----- STORE VALID ROW -----
                $this->validRows[] = [
                    'student_number' => $student_number,
                    'student_name' => $student_name,
                    'nrc' => $nrc,
                    'dob' => $dateOfBirth,
                    'gender' => $gender,
                    'level' => $level,
                    'regions_state_id' => $region_state_id,
                    'distinct_id' => $distinct_id,
                    'township_id' => $township_data->id,
                    'school_info_id' => $school_info->id,
                    'last_attended_school_name' => $last_attended_school_name,
                    'last_attended_school_township' => $last_attended_school_township,
                    'last_attended_school_grade' => $last_attended_school_grade,
                    'last_attended_school_year' => $last_attended_school_year,
                    'father_name' => $father_name,
                    'mother_name' => $mother_name,
                    'address' => $address,
                    'session_id' => $latestSessionId,
                ];
            } catch (\Exception $e) {
                Log::error("Validation Error: " . $e->getMessage());
                // Developer mode log when no error message display
                // $this->addErrorDuplicate($excelRow, $studentRow, '', 'Validation Error.' . $e->getMessage());
                $this->hasError = true;
            } //end try catch
        }
        // If any validation failed → stop now
        if ($this->hasError) {
            return;
        }
        try {
            // Process each row after validation
            DB::transaction(function () {
                foreach ($this->validRows as $data) {
                    // Delete previous student + parent if exists
                    // $existingStudent = Students::where('student_number', $data['student_number'])->first();
                    // if ($existingStudent) {
                    //     StudentParentInfo::where('student_id', $existingStudent->id)->delete();
                    //     $existingStudent->delete();
                    // }
                    $maxStudentNumber = $this->getMaxStudentNumber();
                    $data['student_number'] = $maxStudentNumber ? $maxStudentNumber + 1 : 1;
                    // Insert student
                    $student = Students::create($data);
                    Promotion::create([
                        'student_id' => $student->id,
                        'session_id' => $data['session_id'],
                        'level' => $data['level'],
                    ]);
                    // Insert parent info
                    StudentParentInfo::create([
                        'student_id' => $student->id,
                        'father_name' => $data['father_name'],
                        'mother_name' => $data['mother_name'],
                        'parent_address' => $data['address'],
                    ]);
                }
            }); //end transaction                    
        } //end of try
        catch (\Exception $e) {
            // Log error for debugging
            Log::error("Import Error: " . $e->getMessage());
            // Show user-friendly message
            $this->errorMessage[] = "Row  failed: " . $e->getMessage();
        } //end catch
    } //end collection

    private function getMaxStudentNumber()
    {
        return Students::max('student_number');
    }
}//end class
