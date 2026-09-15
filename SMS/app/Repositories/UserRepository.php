<?php

namespace App\Repositories;

use App\Models\User;
use App\Traits\Base64ToFile;
use App\Interfaces\UserInterface;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Hash;
use App\Repositories\PromotionRepository;
use App\Repositories\StudentParentInfoRepository;
use App\Repositories\StudentAcademicInfoRepository;
use App\Models\Promotion;
use Carbon\Carbon;

class UserRepository implements UserInterface
{
    use Base64ToFile;
    /**
     * @param mixed $request
     * @return string
     */
    public function createTeacher($request)
    {
        try {
            DB::transaction(function () use ($request) {
                $imageUrl = "";
                if (!empty($request["photo"])) {
                    $photo = $request["photo"];
                    $ext = $photo->getClientOriginalExtension();
                    $image = uniqid() . '.' . $ext;
                    $imageUrl = '/public/upload/teacher/' . $image;
                    $photo->move(public_path() . '/upload/teacher/', $image);
                }
                $user = User::create([
                    'first_name'    => $request['first_name'],
                    'last_name'     => $request['last_name'],
                    'username'      => $request['username'],
                    'education'     => $request['education'],
                    'gender'        => $request['gender'],
                    'nationality'   => $request['nationality'],
                    'phone'         => $request['phone'],
                    'address'       => $request['address'],
                    'nrc'           => $request['nrc'],
                    'photo'         => (!empty($request['photo'])) ? $imageUrl : null,
                    'role'          => $request['role'],
                    'password'      => Hash::make($request['password']),
                    'teacher_fees'  => $request['teacher_fees'],
                    'teacher_level' => $request['teacher_level'],
                    'city_id'       => $request['city_id'] ?? null,
                    'township_id'   => $request['township_id'],
                    'distinct_geo'  => $request['distinct_id'],
                    'division'      => $request['region_states_id'],
                    'trc'           => $request['trc'],
                    'remarks'       => $request['remarks'],
                    'joined_date'   => $request['joined_date'],
                ]);
                $user->givePermissionTo(
                    'create exams',
                    'view exams',
                    'create exams rule',
                    'view exams rule',
                    'edit exams rule',
                    'delete exams rule',
                    'take attendances',
                    'view attendances',
                    'create assignments',
                    'view assignments',
                    'save marks',
                    'view users',
                    'view routines',
                    'view syllabi',
                    'view events',
                    'view notices',
                );
            });
        } catch (\Exception $e) {
            throw new \Exception('Failed to create Teacher. ' . $e->getMessage());
        }
    }

    public function IsOverStudentRecordLimit()
    {
        $limit = env('STUDENT_RECORD_COUNT_LIMIT');
        if ($limit !== null && is_numeric($limit) && intval($limit) > 0) {
            $currentCount = User::where('role', 'Student')->count();
            if ($currentCount >= intval($limit)) {
                throw new \Exception('Student record count limitation reached. Max allowed: ' . intval($limit) . ' please contact system administrator.'); // You can customize this message
                return true; // Indicate that the limit has been reached   
            }
            return false;
        }
    }

    /**
     * @param mixed $request
     * @return string
     */
    public function createStudent($request)
    {
        try {
            if ($this->IsOverStudentRecordLimit()) {
                return; // Stop further execution if the limit is reached
            }
            DB::transaction(function () use ($request) {
                $birthday = null;
                if (!empty($request['birthday'])) {
                    $birthday = Carbon::createFromFormat(
                        'd/m/Y',
                        $request['birthday']
                    )->format('Y-m-d');
                }
                $imageUrl = "";
                if (!empty($request["photo"])) {
                    $photo = $request["photo"];
                    $ext = $photo->getClientOriginalExtension();
                    $image = uniqid() . '.' . $ext;
                    $imageUrl = '/public/upload/student/' . $image;
                    $photo->move(public_path() . '/upload/student/', $image);
                }
                $student = User::create([
                    'first_name'    => $request['first_name'],
                    'last_name'     => $request['last_name'],
                    'username'      => $request['username'],
                    'gender'        => $request['gender'],
                    'phone'         => $request['phone'] ?? null,
                    'address'       => $request['address'],
                    'nrc'           => $request['nrc'],
                    'school_registered_year' => $request['school_registered_year'],
                    'photo'         => (!empty($request['photo'])) ? $imageUrl : null,
                    'birthday'      => $birthday,
                    'blood_type'    => $request['blood_type'],
                    'role'          => 'Student',
                    'password'      => Hash::make($request['password']),
                    'city_id'       => $request['city_id'] ?? null,
                    'township_id'   => $request['township_id'],
                    'student_height' => $request['student_height'],
                    'is_stay_hostel' => $request['is_stay_hostel'],
                    'is_take_ferry' => $request['is_take_ferry'],
                    'distinct_geo' => $request['distinct_id'],
                    'division' => $request['region_states_id'],
                ]);

                // Store Parents' information
                $studentParentInfoRepository = new StudentParentInfoRepository();
                $studentParentInfoRepository->store($request, $student->id);

                // Store Academic information
                $studentAcademicInfoRepository = new StudentAcademicInfoRepository();
                $studentAcademicInfoRepository->store($request, $student->id);

                // Assign student to a Class and a Section
                $promotionRepository = new PromotionRepository();
                $promotionRepository->assignClassSection($request, $student->id);

                $student->givePermissionTo(
                    'view attendances',
                    'view assignments',
                    'submit assignments',
                    'view exams',
                    'view marks',
                    'view users',
                    'view routines',
                    'view syllabi',
                    'view events',
                    'view notices',
                );
            });
        } catch (\Exception $e) {
            throw new \Exception('Failed to create Student. ' . $e->getMessage());
        }
    }
    public function updateStudent($request)
    {
        try {
            DB::transaction(function () use ($request) {
                $birthday = null;
                if (!empty($request['birthday'])) {
                    $birthday = Carbon::createFromFormat(
                        'd/m/Y',
                        $request['birthday']
                    )->format('Y-m-d');
                }
                $imageUrl = "";
                if (!empty($request["photo"])) {
                    $photo = $request["photo"];
                    $ext = $photo->getClientOriginalExtension();
                    $image = uniqid() . '.' . $ext;
                    $imageUrl = '/public/upload/student/' . $image;
                    $photo->move(public_path() . '/upload/student/', $image);
                } else {
                    $imageUrl = $request['profile_url'];
                }
                User::where('id', $request['student_id'])->update([
                    'first_name'    => $request['first_name'],
                    'last_name'     => $request['last_name'],
                    'username'         => $request['username'],
                    'gender'        => $request['gender'],
                    'phone'         => $request['phone'],
                    'address'       => $request['address'],
                    'nrc'      => $request['nrc'],
                    'school_registered_year' => $request['school_registered_year'],
                    'photo'         => $imageUrl,
                    'birthday'      =>  $birthday,
                    'blood_type'    => $request['blood_type'],
                    'role'          => 'Student',
                    // 'password'      => Hash::make($request['password']),
                    'password'      => $request['password'],
                    'city_id'       => $request['city_id'] ?? null,
                    'township_id'   => $request['township_id'],
                    'student_height' => $request['student_height'],
                    'is_stay_hostel' => $request['is_stay_hostel'],
                    'is_take_ferry' => $request['is_take_ferry'],
                    'distinct_geo' => $request['distinct_id'],
                    'division' => $request['region_states_id'],
                ]);

                // Update Parents' information
                $studentParentInfoRepository = new StudentParentInfoRepository();
                $studentParentInfoRepository->update($request, $request['student_id']);
                $studentAcademicInfoRepository = new StudentAcademicInfoRepository();
                $studentAcademicInfoRepository->update($request, $request['student_id']);

                // Update Student's ID card number
                $promotionRepository = new PromotionRepository();
                $promotionRepository->update($request, $request['student_id']);
            });
        } catch (\Exception $e) {
            throw new \Exception('Failed to update Student. ' . $e->getMessage());
        }
    }

    public function updateTeacher($request)
    {
        try {
            DB::transaction(function () use ($request) {
                $imageUrl = "";
                if (!empty($request["photo"])) {
                    $photo = $request["photo"];
                    $ext = $photo->getClientOriginalExtension();
                    $image = uniqid() . '.' . $ext;
                    $imageUrl = '/public/upload/teacher/' . $image;
                    $photo->move(public_path() . '/upload/teacher/', $image);
                }
                User::where('id', $request['teacher_id'])->update([
                    'first_name'    => $request['first_name'],
                    'last_name'     => $request['last_name'],
                    'username'         => $request['username'],
                    'gender'        => $request['gender'],
                    'nationality'   => $request['nationality'],
                    'phone'         => $request['phone'],
                    'address'       => $request['address'],
                    'education'      => $request['education'],
                    'nrc'           => $request['nrc'],
                    'photo'         => (!empty($request['photo'])) ? $imageUrl : null,
                    'password'      => $request['password'],
                    'role'          => $request['role'],
                    'teacher_fees'  => $request['teacher_fees'],
                    'teacher_level' => $request['teacher_level'],
                    'city_id'       => $request['city_id'] ?? null,
                    'township_id'   => $request['township_id'],
                    'trc'           => $request['trc'],
                    'remarks'       => $request['remarks'],
                    'distinct_geo' => $request['distinct_id'],
                    'division' => $request['region_states_id'],
                    'joined_date' => $request['joined_date'],
                ]);
            });
        } catch (\Exception $e) {
            throw new \Exception('Failed to update Teacher. ' . $e->getMessage());
        }
    }

    public function getAllStudents($session_id, $class_id = null, $section_id = null, $stayHostel = null, $takeFerry = null, $search = null, $is_inactive = null)
    {
        // dd($session_id, $class_id, $section_id, $stayHostel, $takeFerry, $search, $is_inactive);
        try {
            $query = Promotion::with(['student.academic_info', 'schoolClass'])
                // ->where('session_id', $session_id) => in case of getting all students across sections/classes(2026/02/04)
                ->Where('session_id', $session_id)
                ->whereHas(
                    'student',
                    fn($q) =>
                    $q->where('is_inactive',  0)
                );
            if ($is_inactive == 1) {
                $query = Promotion::with(['student.academic_info', 'schoolClass']);
            }
            if ($class_id && $class_id != 0) {
                $query->where('class_id', $class_id);
            }
            if ($search) {
                $search = strtolower($search);
                $query->whereHas('student', function ($q) use ($search) {
                    $q->whereRaw('LOWER(first_name) LIKE ?', ["%{$search}%"])
                        ->orWhereRaw('LOWER(last_name) LIKE ?', ["%{$search}%"])
                        ->orWhereRaw('LOWER(username) LIKE ?', ["%{$search}%"])
                        ->orWhereRaw('LOWER(phone) LIKE ?', ["%{$search}%"])
                        ->orWhereRaw('LOWER(gender) LIKE ?', ["%{$search}%"])
                        ->orWhereRaw('LOWER(id_card_number) LIKE ?', ["%{$search}%"]);
                });
            }
            if ($section_id && $section_id != 0) {
                $query->where('section_id', $section_id);
            }
            if ($stayHostel != null) {
                $query->whereHas('student', function ($q) use ($stayHostel) {
                    $q->where('is_stay_hostel', $stayHostel);
                });
            }
            if ($takeFerry != null) {
                $query->whereHas('student', function ($q) use ($takeFerry) {
                    $q->where('is_take_ferry', $takeFerry);
                });
            }
            // dd($query->toSql(), $query->getBindings()); // Debugging: Show the SQL query and bindings
            return $query->orderBy('created_at', 'desc')->paginate(10); //  paginator with search applied
        } catch (\Exception $e) {
            throw new \Exception('Failed to get all Students. ' . $e->getMessage());
        }
    }
    public function getAllStudentsBySessionId($session_id)
    {
        try {
            $query = Promotion::with('student.academic_info', 'schoolClass')
                ->where('session_id', $session_id)
                ->whereHas('student');
            return $query->get();
        } catch (\Exception $e) {
            throw new \Exception('Failed to get all Students. ' . $e->getMessage());
        }
    }
    public function getAllStudentsByTeacher($teacher_id, $session_id, $search = null, $class_id = null, $section_id = null)
    {
        try {
            $query = Promotion::with('student.academic_info', 'schoolClass')
                ->where('session_id', $session_id)
                ->whereHas('student', function ($q) {
                    $q->where('is_inactive', 0);
                })
                ->whereHas('schoolClass.assignedTeachers', function ($q) use ($teacher_id) {
                    $q->where('teacher_id', $teacher_id)
                        ->where('is_main_on_class_subject', 1);
                });

            if ($class_id && $class_id != 0) {
                $query->where('class_id', $class_id);
            }

            if ($section_id && $section_id != 0) {
                $query->where('section_id', $section_id);
            }

            if ($search) {
                $search = strtolower($search);
                $query->whereHas('student', function ($q) use ($search) {
                    $q->whereRaw('LOWER(first_name) LIKE ?', ["%{$search}%"])
                        ->orWhereRaw('LOWER(last_name) LIKE ?', ["%{$search}%"])
                        ->orWhereRaw('LOWER(username) LIKE ?', ["%{$search}%"])
                        ->orWhereRaw('LOWER(phone) LIKE ?', ["%{$search}%"])
                        ->orWhereRaw('LOWER(gender) LIKE ?', ["%{$search}%"])
                        ->orWhereRaw('LOWER(id_card_number) LIKE ?', ["%{$search}%"]);
                });
            }
            return $query->paginate(10);
        } catch (\Exception $e) {
            throw new \Exception('Failed to get students for teacher. ' . $e->getMessage());
        }
    }

    public function getMaleFemaleTeacherCount()
    {
        try {
            return User::where('role', 'Teacher')
                ->where('teacher_level', '<>', 'ကျောင်းဝန်ထမ်း')
                ->selectRaw("
                        SUM(CASE WHEN LOWER(gender) = 'male' THEN 1 ELSE 0 END) as male_count,
                        SUM(CASE WHEN LOWER(gender) = 'female' THEN 1 ELSE 0 END) as female_count
                    ")
                ->first();
        } catch (\Exception $e) {
            throw new \Exception('Failed to get male female student count. ' . $e->getMessage());
        }
    }

    public function getAllStudentsBySession($session_id)
    {
        $promotionRepository = new PromotionRepository();
        return $promotionRepository->getAllStudentsBySession($session_id);
    }

    public function getAllStudentsBySessionCount($session_id)
    {
        $promotionRepository = new PromotionRepository();
        return $promotionRepository->getAllStudentsBySessionCount($session_id);
    }

    public function getFerryStudentCount($session_id)
    {
        $promotionRepository = new PromotionRepository();
        return $promotionRepository->getFerryStudentCount($session_id);
    }
    public function getHostelStudentCount($session_id)
    {
        $promotionRepository = new PromotionRepository();
        return $promotionRepository->getHostelStudentCount($session_id);
    }
    public function getMaleHostelStudentCount($session_id)
    {
        $promotionRepository = new PromotionRepository();
        return $promotionRepository->getMaleHostelStudentCount($session_id);
    }
    public function getFemaleHostelStudentCount($session_id)
    {
        $promotionRepository = new PromotionRepository();
        return $promotionRepository->getFemaleHostelStudentCount($session_id);
    }
    public function findStudent($id)
    {
        try {
            return User::with('parent_info', 'academic_info', 'distinct', 'region')->where('id', $id)->first();
        } catch (\Exception $e) {
            throw new \Exception('Failed to get Student. ' . $e->getMessage());
        }
    }
    public function findTeacher($id)
    {
        try {
            // $teacher_data = User::where('id', $id)->where('role', 'teacher')->first();
            // var_dump($teacher_data);
            // return $teacher_data;
            return User::where('id', $id)->where('role', 'Teacher')->orWhere('role', 'Staff')->first();
        } catch (\Exception $e) {
            throw new \Exception('Failed to get Teacher. ' . $e->getMessage());
        }
    }
    public function getAllTeachers()
    {
        try {
            return User::where('role', 'Teacher')->where('teacher_level', '<>', 'ကျောင်းဝန်ထမ်း')->get();
        } catch (\Exception $e) {
            throw new \Exception('Failed to get all Teachers. ' . $e->getMessage());
        }
    }

    //Get staff
    public function getAllStaff()
    {
        try {
            return User::where('role', 'Staff')->where('teacher_level', '=', 'ကျောင်းဝန်ထမ်း')->get();
        } catch (\Exception $e) {
            throw new \Exception('Failed to get all Teachers. ' . $e->getMessage());
        }
    }

    // public function getTeacherQuery()
    // {
    //     try {
    //         return User::where('role', 'Teacher')->orWhere('role', 'Staff'); // just return query, no ->get()
    //     } catch (\Exception $e) {
    //         throw new \Exception('Failed to build teacher query. ' . $e->getMessage());
    //     }
    // }
    public function getTeacherQuery()
    {
        try {
            return User::where(function ($q) {
                $q->where('role', 'Teacher')
                    ->orWhere('role', 'Staff');
            });
        } catch (\Exception $e) {
            throw new \Exception('Failed to build teacher query. ' . $e->getMessage());
        }
    }

    public function getAllPositions()
    {
        return User::select('teacher_level')->distinct()->pluck('teacher_level');
    }

    public function getStaffByPosition($session_id, $position)
    {
        return User::where('teacher_level', $position)->get();
    }

    public function changePassword($new_password)
    {
        try {
            return User::where('id', auth()->user()->id)->update([
                'password'  => Hash::make($new_password)
            ]);
        } catch (\Exception $e) {
            throw new \Exception('Failed to change password. ' . $e->getMessage());
        }
    }

    /**
     * Delete a student and related info
     * @param int $id
     * @return void
     */
    public function deleteStudent($id)
    {
        try {
            DB::transaction(function () use ($id) {
                // Delete related parent info
                $studentParentInfoRepository = new StudentParentInfoRepository();
                $studentParentInfoRepository->delete($id);
                // Delete related academic info
                $studentAcademicInfoRepository = new StudentAcademicInfoRepository();
                $studentAcademicInfoRepository->delete($id);
                // Delete promotion/class-section assignment
                $promotionRepository = new PromotionRepository();
                $promotionRepository->delete($id);
                // Delete the student user
                User::where('id', $id)->where('role', 'Student')->delete();
            });
        } catch (\Exception $e) {
            throw new \Exception('Failed to delete Student. ' . $e->getMessage());
        }
    }

    /**
     * Delete a teacher
     * @param int $id
     * @return void
     */
    public function deleteTeacher($id)
    {
        try {
            DB::transaction(function () use ($id) {
                // Delete the teacher user
                User::where('id', $id)->where('role', 'Teacher')->delete();
            });
        } catch (\Exception $e) {
            throw new \Exception('Failed to delete Teacher. ' . $e->getMessage());
        }
    }

    public function getTeacherByClassId($class_id)
    {
        return User::whereHas('assignedTeachers', function ($q) use ($class_id) {
            $q->where('class_id', $class_id);
        })
            ->where('role', 'Teacher')
            ->get();
    }

    public function getAttendanceStudents($session_id, $class_id = null)
    {
        try {
            $query = Promotion::with('student')
                ->where('session_id', $session_id)
                ->whereHas('student', function ($q) {
                    $q->where('is_inactive', 0);
                });
            if (!empty($class_id)) {
                $query->where('class_id', $class_id);
            }
            return $query->paginate(10);
        } catch (\Exception $e) {
            throw new \Exception('Failed to get students: ' . $e->getMessage());
        }
    }
    public function getStudentsByStudentId($session_id, $class_id = null, $student_id = null)
    {
        try {
            $query = Promotion::with('student')
                ->where('session_id', $session_id);
            if (!empty($class_id)) {
                $query->where('class_id', $class_id);
            }
            if (!empty($student_id)) {
                $query->where('student_id', $student_id);
            }
            return $query->paginate(10);
        } catch (\Exception $e) {
            throw new \Exception('Failed to get students: ' . $e->getMessage());
        }
    }

    public function inactiveStudent(int $student_id, array $data): bool
    {
        $inactivestudent = User::where('id', $student_id)->first();

        if (!$inactivestudent) {
            return false;
        }
        $inactivestudent->is_inactive = $data['is_inactive'] ?? 1;
        $inactivestudent->reason = $data['reason'] ?? null;
        $inactivestudent->is_inactive_date = $data['is_inactive_date'] ?? null;

        return $inactivestudent->save();
    }

    public function getAllStudentsForMarks($current_session, $class_id, $section_id = null)
    {
        try {
            $query = Promotion::with('student.academic_info', 'schoolClass')
                ->where('session_id', $current_session)
                ->where('class_id', $class_id)
                // ->where('section_id', $section_id)
                ->whereHas('student', function ($q) {
                    $q->where('is_inactive', 0);
                });
            return $query->orderBy('created_at', 'desc')->get();
        } catch (\Exception $e) {
            throw new \Exception('Failed to get all Students for Marks. ' . $e->getMessage());
        }
    }

    public function createUser(array $data)
    {

        $gender = $data['gender'] ?? 'male';
        $address = $data['address'] ?? 'Yangon';

        User::create([
            'first_name'             => $data['first_name'] ?? null,
            'last_name'              => $data['last_name'] ?? $data['first_name'] ?? null,
            'username'               => $data['username'] ?? null,
            'email'                  => $data['email'] ?? null,
            'gender'                 => $gender,
            'phone'                  => $data['phone'] ?? null,
            'address'                => $address,
            'city_id'                => $data['city_id'] ?? null,
            'township_id'            => $data['township_id'] ?? null,
            'photo'                  => $data['photo'] ?? null,
            'birthday'               => $data['birthday'] ?? null,
            'religion'               => $data['religion'] ?? null,
            'blood_type'             => $data['blood_type'] ?? null,
            'role'                   => $data['role'] ?? null,
            'teacher_fees'           => $data['teacher_fees'] ?? 0.00,
            'teacher_level'          => $data['teacher_level'] ?? null,
            'trc'                    => $data['trc'] ?? null,
            'remarks'                => $data['remarks'] ?? null,
            'student_height'         => $data['student_height'] ?? null,
            'is_stay_hostel'         => $data['is_stay_hostel'] ?? 0,
            'is_take_ferry'          => $data['is_take_ferry'] ?? 0,
            'distinct_geo'           => $data['distinct_geo'] ?? null,
            'division'               => $data['division'] ?? null,
            'school_registered_year' => $data['school_registered_year'] ?? null,
            'nrc'                    => $data['nrc'] ?? null,
            'education'              => $data['education'] ?? null,
            'nationality'            => $data['nationality'] ?? null,
            'email_verified_at'      => $data['email_verified_at'] ?? null,
            'password'               => Hash::make($data['password']),
            'remember_token'         => $data['remember_token'] ?? null,
            'joined_date'            => $data['joined_date'] ?? null,
            'reason'                 => $data['reason'] ?? null,
            'is_inactive_date'       => $data['is_inactive_date'] ?? null,
        ]);
    }

    public function updateUser(int $id, array $data)
    {
        $user = User::findOrFail($id);

        $user->first_name   = $data['first_name'] ?? $user->first_name;
        $user->email    = $data['email'] ?? $user->email;
        $user->username     = $data['username'] ?? $user->username;
        $user->phone        = $data['phone'] ?? $user->phone;
        $user->division = $data['division'] ?? $user->division;
        $user->distinct_geo = $data['distinct_geo'] ?? $user->distinct_geo;
        $user->township_id  = $data['township_id'] ?? $user->township_id;
        $user->role         = $data['role'] ?? $user->role;

        $user->save();
    }
}
