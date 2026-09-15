<?php

namespace App\Http\Controllers;

use App\Interfaces\IUserRepository;
use Illuminate\Http\Request;
use App\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use App\Http\Resources\UserProfileResource;
use Illuminate\Support\Facades\Cache;

class UserProfileController extends RBACController
{
    protected IUserRepository $users;

    public function __construct(IUserRepository $users){
        $this->users = $users;
    }

    /**
     * Return the authenticated user's profile.
     */
    public function show(Request $request): JsonResponse
    {
        $user = $request->user();
        if (! $user) {
            return ApiResponse::sendResponseFailed(null, 'Unauthenticated', 401);
        }
        // Convert user model to array so we can append computed fields
        $data = $user->toArray();
        // Add user_name: prefer `username`, fall back to first + last name if available
        $data['user_name'] = $user->username ?? $user->email ?: null;
        $data['created_at'] = $user->created_at;
        $data['updated_at'] = $user->updated_at ?? null;
        // Add role: prefer explicit `role` attribute on user model
        $data['role'] = $user->role ?? 'School Admin';

        return ApiResponse::sendResponse(new UserProfileResource($data), 'Profile retrieved', 200);
    }

    /**
     * Update the authenticated user's profile (safe fields only).
     */
    public function update(Request $request): JsonResponse
    {
        $user = $request->user();
        if (! $user) {
            return ApiResponse::sendResponseFailed(null, 'Unauthenticated', 401);
        }
        $data = $request->validate([
            'email' => 'sometimes|email',
            // add additional updatable fields as needed
        ]);
        $data['name'] =$request->name;
        $user->fill($data);
        $user->save();
        return ApiResponse::sendResponse($user, 'Profile updated', 200);
    }
}
