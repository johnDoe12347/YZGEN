<?php

namespace App\Http\Controllers;

use App\Interfaces\IUserRepository;
use App\Http\Requests\SetNewUserPasswordRequest;
use App\Http\Requests\ResetPasswordRequest;
use App\Responses\ApiResponse;
use App\Http\Resources\ResetPasswordResource;
use Illuminate\Support\Facades\Cache;

class UserPasswordController extends RBACController
{
    protected IUserRepository $users;

    public function __construct(IUserRepository $users){
        $this->users = $users;
    }

    public function setNewUserPassword(SetNewUserPasswordRequest $request)
    {
        $result = $this->users->setNewPassword($request->validated());

        if (!$result['status']) {
            return response()->json([
                'success' => false,
                'message' => $result['message']
            ], 400);
        }

        return response()->json([
            'success' => true,
            'message' => 'Password changed successfully',
            'data' => new ResetPasswordResource ($result['data'])
        ], 200);
    }

    public function resetPassword(ResetPasswordRequest $request)
    {
        $result = $this->users->resetPassword($request->validated());

        if (!$result['status']) {
            return ApiResponse::sendResponseFailed(null, $result['message'], 400);
        }

        return ApiResponse::sendResponse(new ResetPasswordResource($result['data']),'Reset Password Successfully',);
    } 
}
