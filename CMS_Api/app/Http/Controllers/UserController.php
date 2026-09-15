<?php

namespace App\Http\Controllers;

use App\Http\Resources\UserResource;
use App\Interfaces\IUserRepository;
use App\Responses\ApiResponse;
use Illuminate\Database\QueryException;
use App\Http\Requests\UserCreateRequest;
use App\Http\Requests\UserUpdateRequest;
use Illuminate\Support\Facades\Cache;

class UserController extends RBACController
{
    protected IUserRepository $users;
    public function __construct(IUserRepository $users)
    {
        $this->users = $users;
    }

    public function index()
    {
        try {
            $allusers = request()->query('q');
            if($allusers) {
                $all = $this->users->dropdownUser();
                return ApiResponse::sendResponse($all, 'Users retrieved successfully');
            }
            $users = $this->users->getAll();
            return ApiResponse::sendResponse(UserResource::collection($users)->resolve(), 'Users retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve users');
        }
    }

    public function show($id)
    {
        try {
            $user = $this->users->getById($id);
            if (!$user) {
                return ApiResponse::sendResponseFailed([], 'User not found', 404);
            }
            return ApiResponse::sendResponse(new UserResource($user), 'User retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve user');
        }
    }

    public function destroy($id)
    {
        $this->authorizeAccess('enable_delete');
        try {
            Cache::flush();
            $result = $this->users->delete($id);
            if (!$result) {
                return ApiResponse::sendResponseFailed([], 'User not found', 404);
            }
            return ApiResponse::sendResponse([], 'User deleted successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to delete user');
        }
    }

    public function store(UserCreateRequest $request)
    {
        $this->authorizeAccess('enable_create');
        try {
            Cache::flush();
            $user = $this->users->create($request->validated());
            return ApiResponse::sendResponse(new UserResource($user), 'User created successfully');
        }  catch (QueryException $e) {
        // duplicate email error (MySQL unique constraint)
        if (str_contains($e->getMessage(), 'users_email_unique')) {
            return ApiResponse::sendResponseFailed(
                [],
                'User already exists (duplicate email).'
            );
        }

        return ApiResponse::sendResponseFailed([], 'Database error');

        } catch (\Exception $e) {
                return ApiResponse::sendResponseFailed([], 'Something went wrong');
            }
    }

    public function update(UserUpdateRequest $request, $id)
    {
        $this->authorizeAccess('enable_update');
        try {
            Cache::flush();
            $user = $this->users->getById($id);
            if (!$user) {
                return ApiResponse::sendResponseFailed([], 'User not found', 404);
            }
            $user = $this->users->update($id, $request->validated());
            return ApiResponse::sendResponse(new UserResource($user), 'User updated successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to update user');
        }
    }

}