<?php

namespace App\Repositories;
use App\Interfaces\IUserRepository;
use App\Models\UserModel;
use App\Models\User;
use Illuminate\Support\Facades\Auth;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\Hash;
use Throwable;

class UserRepository implements IUserRepository
{
    public function getAll()
    {
        $currentUser = Auth::user();
        
        $query = UserModel::with(['userrole', 'role'])->where('is_delete', 0);
        if (!$currentUser || $currentUser->is_system_user != 1) {
            $query->where('is_system_user', '!=', 1);
        }
        return $query->get();
    }
    public function dropdownUser()
    {
        return UserModel::where('is_delete',0)->select('id','name','is_system_user')->get();
    }
    public function getById($id)
    {
        return UserModel::where('is_delete', 0)->find($id);
    }
    public function delete($id)
    {
        $user = UserModel::where('is_delete', 0)->find($id);
        if ($user) {
            $user['is_delete'] = 1;
            $user['deleted_at'] = now();
            $user->save();
            return true;
        }
        return false;
    }

    public function create(array $data)
    {
        $data['password'] = Hash::make($data['password']);
        $data['created_at'] = now();
        $user = UserModel::create($data);
        return $user->fresh();
    }

    public function update($id, array $data)
    {
        $user = UserModel::where('id', $id)
            ->where('is_delete', 0)
            ->first();

        if (!$user) {
            return null;
        }
        $user->update([
            'name' => $data['name'] ?? $user->name,
            'email' => $data['email'] ?? $user->email,
            'department_id' => $data['department_id'] ?? $user->department_id,
            'profile_path' => $data['profile_path'] ?? $user->profile_path,
            'updated_at' => now(),
        ]);
        return $user;
    }

    public function verifyOtp(array $data)
    {
        try {
            $user = UserModel::where('email', $data['email'])->first();
            //Log::info('OTP verify query result:', ['data' => $user]);
            if(!$user){
                return false;
            }
            if($user->otp == $data['otp']){
                $user->save();
             //Update is_approved
            //  $schoolInfo = SchoolInfo::find($user->school_info_id);
            //  if($schoolInfo){
            //     $schoolInfo->is_approved = 1;
            //     $schoolInfo->save();
            //     return $user;
            //  }
            } else {
                $user = null;
                return $user;
            }
        } catch (Throwable $e) {
            report($e);
            return null;
        }
    }

    public function setNewPassword(array $data)
    {
        try {
            $user = UserModel::where('email', $data['email'])->first();
            if (!$user) {
                return [
                    'status' => false,
                    'message' => 'User Not Found'
                ];
            }
            if (!Hash::check($data['current_password'], $user->password)) {
                return [
                    'status' => false,
                    'message' => 'Current password is incorrect'
                ];
            }
            $user->password = Hash::make($data['new_password']);
            $user->save();

            return ['status' => true,'data' => $user];

        } catch (\Throwable $e) {

            report($e);

            return [
                'status' => false,
                'message' => $e->getMessage()
            ];
        }
    }

    public function sign(array $data){
        try{
            $inputtedSignedAttempts=$data['signin_attempts']; // initially assume that 0
            // Ensure the  user exists
            $user = UserModel::where('email', $data['email'])->where('is_delete', 0)->first();
            if (!$user) {
                return [
                    'status' => false,
                    'message' => 'User Not Found',
                ];
            }
            // check user is already locked in database
            if ($user->is_locked === 1) {
                //saving every sign_attempts that provided by mobile side.
                $user->signin_attempts=$inputtedSignedAttempts;
                $user->save();
                return [
                    'status' => false,
                    'message' => 'Your account is locked by the system.Please contact to bank',
                ];
            }
            // Verify password
            if (! Hash::check($data['password'], $user->password)) {
                //saving every sign_attempts that provided by mobile side.
                $user->signin_attempts=$inputtedSignedAttempts;
                $user->save();
                //locked the user's account when sign attempts is greater than 5 times
                if($user->signin_attempts >= config('auth.signin_attempt_count')){
                    $user->is_locked=true;
                    //locked the account because of sign attempts rule.
                    $user->save();
                }
                return [
                    'status' => false,
                    'message' => 'Invalid password',
                ];
            }
            // Create a Sanctum token for API auth
            $token = $user->createToken('api-token')->plainTextToken;

            return [
                'status' => true,
                'message' => 'User login successfully',
                'data' => [
                    'user' => [
                        'id'   => $user->id,
                        'department_id' => $user->department_id,
                        'name' => $user->name,
                        'email' => $user->email,
                        'profile_path'=> $user->profile_path,
                        'is_system_user' => $user->is_system_user,
                        'signin_attempts' => $user->signin_attempts,
                        'is_remember_me' => $user->is_remember_me,
                        'created_at'    => $user->created_at,
                        'updated_at' => $user->updated_at
                    ],
                    'token' => $token,
                ],
            ];
        }catch(Throwable $e){
            report($e);
            return ['status' => false, 'message' => 'Server error'];
        }
    }

    public function getUserByEmail(array $data)
    {
        $user = UserModel::where('email', $data['email'])->first();
        if(!$user){
            return ['status' => false, 'message' => 'User Not Found'];
        }
        return $user;
    }

    public function resetPassword(array $data)
    {
        $user = UserModel::where('id', $data['id'])->where('email', $data['email'])->first();

        if (!$user) {
            return ['status' => false,'message' => 'User Not Found'];
        }

        $user->password = Hash::make($data['password']);
        $user->signin_attempts = 0;
        $user->is_locked = 0;
        $user->save();

        return [
            'status' => true,
            'message' => 'Password Reset Successfully',
            'data' => $user
        ];
    }
}
