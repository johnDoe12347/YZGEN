<?php

namespace App\Http\Controllers;

use App\Models\User;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Hash;
use Illuminate\Support\Facades\Validator;
use Illuminate\Support\Facades\Auth;


class AuthController extends Controller
{
    public function login()
    {
        if (Auth::check()) {
            return redirect()->back();
        }
        return view('login');
    }
    //     public function process(Request $request){
    //         try{
    //             $validate=Validator::make($request->all(),[
    //                 'username'=>['required'],
    //                 'password'=>['required']
    //             ]);
    //             if($validate->passes()){
    //                 if(Auth::attempt(['username'=>$request->username,'password'=>$request->password])){
    //                     if(session('redirect_url')){
    //                         return redirect(session('redirect_url'));
    //                     }
    //                     return redirect()->route('dashboard');
    //                 }
    //                 return redirect()->back()->with('error',' Either Username or Password is wrong');
    // }
    //             return redirect()->back()->withErrors($validate);
    //         }
    //         catch(\Exception $e){
    //             return redirect()->back()->with('error',$e->getMessage());
    //         }
    //     }

    public function process(Request $request)
    {
        try {
            $validate = Validator::make($request->all(), [
                'username' => ['required'],
                'password' => ['required']
            ]);
            if ($validate->passes()) {
                if (Auth::attempt(['username' => $request->username, 'password' => $request->password])) {

                    // 🔐 After login success
                    $user = Auth::user();
                    $class_id = null;

                    // if ($user->role === 'student') {
                    //     if (session()->has('browse_session_id')) {
                    //         $class_info = \App\Models\Promotion::where('session_id', session('browse_session_id'))
                    //             ->where('student_id', $user->id)
                    //             ->first();
                    //     } else {
                    //         $latest_session = \App\Models\SchoolSession::latest()->first();
                    //         if ($latest_session) {
                    //             $class_info = \App\Models\Promotion::where('session_id', $latest_session->id)
                    //                 ->where('student_id', $user->id)
                    //                 ->first();
                    //         }
                    //     }

                    //     if (!empty($class_info)) {
                    //         $class_id = $class_info->class_id;
                    //     }
                    // }

                    if (session('redirect_url')) {
                        return redirect(session('redirect_url'));
                    }

                    if ($user->role === 'TownshipUserRole') {
                        return redirect()->route('townshipDashboard', [
                            'township_id' => $user->township_id
                        ]);
                    } else {
                        return redirect()->route('dashboard');
                    }
                }

                return redirect()->back()->with('error', 'Either Username or Password is wrong');
            }

            return redirect()->back()->withErrors($validate);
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
                return redirect()->back()->withErrors($validate)->withInput();
            }
            // Check old password
            if (!Hash::check($request->old_password, Auth::user()->password)) {
                return redirect()->back()->withErrors([
                    'old_password' => __('localizationkeys.oldpwdincorrect')
                ]);
            }
            // Update password
            User::where('id', Auth::user()->id)->update([
                'password' => Hash::make($request->new_password)
            ]);
            return redirect()->back()->with('status', __('localizationkeys.Passwordchangsuccessfully'));
        } catch (\Exception $e) {
            throw new \Exception('Failed to change password. ' . $e->getMessage());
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
