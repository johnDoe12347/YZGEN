<?php

namespace App\Http\Controllers;

use App\Models\User;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Hash;
use Illuminate\Support\Facades\Validator;
use Illuminate\Support\Facades\Auth;
use App\Interfaces\AssignedTeacherInterface;
use App\Interfaces\SchoolSessionInterface;
use App\Traits\SchoolSession;

class AuthController extends Controller
{
    use SchoolSession;
    protected $assignTeacherRepo;
    protected $schoolSessionRepository;

    public function __construct(AssignedTeacherInterface $assignedTeacher, SchoolSessionInterface $schoolSessionRepository)
    {
        $this->assignTeacherRepo = $assignedTeacher;
        $this->schoolSessionRepository = $schoolSessionRepository;
    }
    public function login()
    {
        if (Auth::check()) {
            return redirect()->route('/');
        }
        $err = "";
        return view('login', compact('err'));
    }
    // public function login()
    // {
    //     if (Auth::check()) {
    //         $role = Auth::user()->role;
    //         if (in_array($role, ['Admin', 'SysAdmin'])) {
    //             return redirect()->route('admin-dashboard');
    //         }
    //         if ($role === 'Teacher') {
    //             return redirect()->route('subject-teacher-dashboard');
    //         }
    //         if ($role === 'Student') {
    //             $user = Auth::user();
    //             if ($user->is_inactive === 1) {
    //                 // dd($user->is_inactive);
    //                 return redirect()->route('login')->with('error', 'Your account is inactive. Please contact the school administration.');
    //                 // abort(403, 'Your account is inactive. Please contact the school administration.');
    //             } else {
    //                 dd($user->is_inactive === 1);
    //                 return redirect()->route('student-dashboard');
    //             }
    //         }
    //     }
    //     return view('login');
    // }

    public function process(Request $request)
    {
        $current_school_session_id = $this->getSchoolCurrentSession();
        try {
            $validate = Validator::make($request->all(), [
                'username' => ['required'],
                'password' => ['required'],
            ]);
            if (!$validate->passes()) {
                return redirect()->back()->withErrors($validate);
            }
            if (!Auth::attempt($request->only('username', 'password'))) {
                return redirect()->back()->with('error', 'Either Username or Password is wrong');
            }
            $user = Auth::user();
            $role = $user->role;
            // Admin / SysAdmin
            if (in_array($role, ['Admin', 'SysAdmin'])) {
                return redirect()->route('admin-dashboard');
            }
            //  Teacher
            elseif ($role === 'Teacher') {
                $isClassOwnerTeacher = $this->assignTeacherRepo->checkClassOwnerTeacher($current_school_session_id, $user->id);
                return $isClassOwnerTeacher ? redirect()->route('class-owner-teacher-dashboard') : redirect()->route('subject-teacher-dashboard');
            }
            // Student
            elseif ($role === 'Student') {
                if ($user->is_inactive === 1) {
                    auth()->logout();
                    $err = 'Your account is inactive. Please contact the school administration.';
                    return view('login', compact('err'));
                } else {
                    return redirect()->route('student-dashboard');
                }
            }
            //  Unknown role
            abort(403, 'Unauthorized role.');
        } catch (\Exception $e) {
            return redirect()->back()->with('error', $e->getMessage());
        }
    }

    public function updatePasword()
    {
        return view('auth.passwords.edit');
    }

    public function processUpdatePasword(Request $request)
{
    try {
        $validate = Validator::make($request->all(), [
            'old_password' => 'required',
            'new_password' => 'required|min:5',
            'new_password_confirmation' => 'required|same:new_password'
        ]);

        if ($validate->fails()) {
            return redirect()->back()->withErrors($validate);
        }

        // Check old password
        if (!Hash::check($request->old_password, Auth::user()->password)) {
            return redirect()->back()->with('error', 'Old password is incorrect');
        }

        // Update password
        User::where('id', Auth::user()->id)->update([
            'password' => Hash::make($request->new_password)
        ]);

        return redirect()->back()->with('status', 'Password changed successfully');

    } catch (\Exception $e) {
        return redirect()->back()->with('error', 'Failed to change password. ' . $e->getMessage());
    }
}

    public function editStudentPassword($id)
    {
        $student = User::findOrFail($id);
        return view('auth.passwords.reset-password', compact('student'));
    }

    public function updateStudentPassword(Request $request, $id)
    {
        try {
            $validate = Validator::make($request->all(), [
                'new_password' => 'required|min:5',
                'new_password_confirmation' => 'required|same:new_password',
            ]);
            if ($validate->fails()) {
                return redirect()->back()->withErrors($validate)->withInput();
            }
            $student = User::findOrFail($id);
            $student->password = Hash::make($request->new_password);
            $student->save();
            return redirect()->back()->with('status', 'Password reset successfully');
        } catch (\Exception $e) {
            return redirect()->back()->with('error', 'Failed to reset password. ' . $e->getMessage());
        }
    }

    public function logout()
    {
        if (Auth::check()) {
            Auth::logout();
            return redirect()->route("login");
        }
    }
}
