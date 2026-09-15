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
use App\Models\Students;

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
                    'username'         => $request['username'],
                    'gender'        => $request['gender'],
                    'nationality'   => $request['nationality'],
                    'phone'         => $request['phone'],
                    'address'       => $request['address'],
                    'education'      => $request['education'],
                    'nrc'           => $request['nrc'],
                    'photo'         => (!empty($request['photo'])) ? $imageUrl : null,
                    'role'          => $request['role'],
                    'password'      => Hash::make($request['password']),
                    'teacher_fees'  => $request['teacher_fees'],
                    'teacher_level' => $request['teacher_level'],
                    'city_id'       => $request['city_id'],
                    'township_id'   => $request['township_id'],
                    'trc'           => $request['trc'],
                    'remarks'       => $request['remarks'],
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

    /**
     * @param mixed $request
     * @return string
     */
    public function createStudent($request)
    {
        try {
            DB::transaction(function () use ($request) {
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
                    'username'         => $request['username'],
                    'gender'        => $request['gender'],
                    'phone'         => $request['phone'],
                    'address'       => $request['address'],
                    'nrc'           => $request['nrc'],
                    'school_registered_year' => $request['school_registered_year'],
                    'photo'         => (!empty($request['photo'])) ? $imageUrl : null,
                    'birthday'      => $request['birthday'],
                    'blood_type'    => $request['blood_type'],
                    'role'          => 'Student',
                    'password'      => Hash::make($request['password']),
                    'city_id'       => $request['city_id'],
                    'township_id'   => $request['township_id'],
                    'student_height' => $request['student_height'],
                    'is_stay_hostel' => $request['is_stay_hostel'],
                    'is_take_ferry' => $request['is_take_ferry'],
                    'distinct_geo' => $request['distinct_geo'],
                    'division' => $request['division'],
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
                    'birthday'      => $request['birthday'],
                    'blood_type'    => $request['blood_type'],
                    'role'          => 'Student',
                    // 'password'      => Hash::make($request['password']),
                    'password'      => $request['password'],
                    'city_id'       => $request['city_id'],
                    'township_id'   => $request['township_id'],
                    'student_height' => $request['student_height'],
                    'is_stay_hostel' => $request['is_stay_hostel'],
                    'is_take_ferry' => $request['is_take_ferry'],
                    'distinct_geo' => $request['distinct_geo'],
                    'division' => $request['division'],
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
                    'city_id'       => $request['city_id'],
                    'township_id'   => $request['township_id'],
                    'trc'           => $request['trc'],
                    'remarks'       => $request['remarks'],
                ]);
            });
        } catch (\Exception $e) {
            throw new \Exception('Failed to update Teacher. ' . $e->getMessage());
        }
    }

    public function getAllStudents($session_id, $class_id = null, $search = null)
    {
        try {
            $query = Promotion::with('student.academic_info')
                ->where('session_id', $session_id);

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

            return $query->paginate(10); // ✅ paginator with search applied
        } catch (\Exception $e) {
            throw new \Exception('Failed to get all Students. ' . $e->getMessage());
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

    public function findStudent($id)
    {
        try {
            return User::with('parent_info', 'academic_info')->where('id', $id)->first();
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
            return User::where('role', 'Teacher')->where('teacher_level', '=', 'ကျောင်းဝန်ထမ်း')->get();
        } catch (\Exception $e) {
            throw new \Exception('Failed to get all Teachers. ' . $e->getMessage());
        }
    }

    public function getTeacherQuery()
    {
        try {
            return User::where('role', 'Teacher')->orWhere('role', 'Staff'); // just return query, no ->get()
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
        DB::transaction(function () use ($id) {

            (new StudentParentInfoRepository())->deleteByStudentId($id);
            (new StudentAcademicInfoRepository())->deleteByStudentId($id);
            (new PromotionRepository())->deleteByStudentId($id);

            Students::where('id', $id)->delete();
        });
    }
    // public function deleteAllStudents()
    // {
    //     DB::transaction(function () {

    //         (new StudentParentInfoRepository())->deleteAllParents();
    //         (new StudentAcademicInfoRepository())->deleteStudentAcademic();
    //         (new PromotionRepository())->deleteStudentPromotions();
    //         Students::query()->delete();
    //     });
    // }
    public function deleteAllStudents(array $studentIds = null)
    {
        DB::transaction(function () use ($studentIds) {

            (new StudentParentInfoRepository())->deleteParents($studentIds);
            (new StudentAcademicInfoRepository())->deleteStudentAcademic($studentIds);
            (new PromotionRepository())->deleteStudentPromotions($studentIds);

            if ($studentIds && count($studentIds) > 0) {
                Students::whereIn('id', $studentIds)->delete();
            }
        });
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
                ->where('session_id', $session_id);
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
            'nationality'            => $data['nationality'] ?? null,
            'phone'                  => $data['phone'] ?? null,
            'address'                => $address,
            'education'              => $data['education'] ?? null,
            'school_registered_year' => $data['school_registered_year'] ?? null,
            'photo'                  => $data['photo'] ?? null,
            'birthday'               => $data['birthday'] ?? null,
            'blood_type'             => $data['blood_type'] ?? null,
            'religion'               => $data['religion'] ?? null,
            'role'                   => $data['role'] ?? null,
            'email_verified_at'      => $data['email_verified_at'] ?? null,
            'password'               => Hash::make($data['password']),
            'remember_token'         => $data['remember_token'] ?? null,
            'teacher_fees'           => $data['teacher_fees'] ?? 0.00,
            'teacher_level'          => $data['teacher_level'] ?? null,
            'city_id'                => $data['city_id'] ?? null,
            'township_id'            => $data['township_id'] ?? null,
            'trc'                    => $data['trc'] ?? null,
            'remarks'                => $data['remarks'] ?? null,
            'student_height'         => $data['student_height'] ?? null,
            'is_stay_hostel'         => $data['is_stay_hostel'] ?? 0,
            'is_take_ferry'          => $data['is_take_ferry'] ?? 0,
            'distinct_geo'           => $data['distinct_geo'] ?? null,
            'division'               => $data['division'] ?? null,
            'nrc'                    => $data['nrc'] ?? null,
            'school_info_id'         => $data['school_info_id'] ?? null,
            'is_remember_me'         => $data['is_remember_me'] ?? 0,
            'signin_attempts'        => $data['signin_attempts'] ?? 0,
            'is_locked'              => $data['is_locked'] ?? 0,
            'is_signin_active'       => $data['is_signin_active'] ?? 0,
        ]);
    }

    public function updateUser(int $id, array $data)
    {
        $user = User::findOrFail($id);

        $user->first_name   = $data['first_name'] ?? $user->first_name;
        $user->email    = $data['email'] ?? $user->email;
        $user->username     = $data['username'] ?? $user->username;
        $user->phone        = $data['phone'] ?? $user->phone;
        $user->distinct_geo = $data['distinct_geo'] ?? $user->distinct_geo;
        $user->township_id  = $data['township_id'] ?? $user->township_id;
        $user->role         = $data['role'] ?? $user->role;
        $user->division     = $data['division'] ?? $user->division;
        $user->save();
    }
}
