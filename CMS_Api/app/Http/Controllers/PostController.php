<?php

namespace App\Http\Controllers;

use App\Http\Requests\PostCreateRequest;
use App\Responses\ApiResponse;
use App\Http\Resources\PostResource;
use App\Interfaces\IPostRepository;
use App\Http\Requests\PostUpdateRequest;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\Cache;

class PostController extends RBACController
{
    protected IPostRepository $posts;
    public function __construct(IPostRepository $posts)
    {
        $this->posts = $posts;
    }

    //frontend integration : apiUrl - https://tst-cms-api.samuraigiant.com/api/v1/post?lng=en 
    public function getPostByLng()
    {
        try {
            $lng = request()->query('lng');
            $post = $this->posts->getByLng($lng);
            return ApiResponse::sendResponse(PostResource::collection($post), 'Posts (public view support) retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Posts');
        }
    }

    public function index()
    {
        try{
            $allPost =request()->query('q');
            if($allPost) {
                $post = $this->posts->dropdownPost();
                return ApiResponse::sendResponse($post, 'Posts retrieved successfully');
            }
            $posts = $this->posts->all();
            return ApiResponse::sendResponse(PostResource::collection($posts), 'Posts retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([],'Failed to retrieve posts');

        }
    }

    public function show($id)
    {
        try {
            $post = $this->posts->find($id);
            if (!$post) {
                return ApiResponse::sendResponseFailed([], 'Post not found', 404);
            }
            return ApiResponse::sendResponse(new PostResource($post), 'Post retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve post');
        }
    }
    public function showDetailById($id)
    {
        try {
            $post = $this->posts->findDetailById($id);
            if (!$post) {
                return ApiResponse::sendResponseFailed([], 'Post not found', 404);
            }
            return ApiResponse::sendResponse(new PostResource($post), 'Post retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve post');
        }
    }

    public function store(PostCreateRequest $request)
    {
        $this->authorizeAccess('enable_create');
        try {
            Cache::flush();
            $data = $request->validated();
            if ($request->hasFile('featured_mobile_image')) {

                $file = $request->file('featured_mobile_image');
                $path = $file->store('posts/featured_images', 'public');
                $data['featured_mobile_image'] = $path;
            }

            if($request->hasFile('featured_desktop_image')) {
                $file = $request->file('featured_desktop_image');
                $path = $file->store('posts/featured_images', 'public');
                $data['featured_desktop_image'] = $path;
            }

            if($request->hasFile('video_url')) {
                $file = $request->file('video_url');
                $path = $file->store('posts/videos', 'public');
                $data['video_url'] = $path;
            }

            $post = $this->posts->create($data);
            return ApiResponse::sendResponse(new PostResource($post), 'Post created successfully');

        } catch (\Exception $e) {
        //     Log::error('Post creation failed', [
        //     'message' => $e->getMessage(),
        //     'file' => $e->getFile(),
        //     'line' => $e->getLine(),
        //     'trace' => $e->getTraceAsString(),
        // ]);
            return ApiResponse::sendResponseFailed([], 'Failed to create post');
        }
    }

    public function update(PostUpdateRequest $request, $id)
    {
        $this->authorizeAccess('enable_update');
        Cache::flush();
        try {
            $post = $this->posts->find($id);
            if (!$post) {
                return ApiResponse::sendResponseFailed([], 'Post not found',404);
            }
            $data = $request->validated();
            if ($request->hasFile('featured_mobile_image')) {

                $file = $request->file('featured_mobile_image');

                $path = $file->store('posts/featured_images', 'public');

                $data['featured_mobile_image'] = $path;
            }
            if($request->hasFile('featured_desktop_image')) {
                $file = $request->file('featured_desktop_image');
                $path = $file->store('posts/featured_images', 'public');
                $data['featured_desktop_image'] = $path;
            }
            if($request->hasFile('video_url')) {
                $file = $request->file('video_url');
                $path = $file->store('posts/videos', 'public');
                $data['video_url'] = $path;
            }
            $updatedpost =$this->posts->update($id,$data);
            return ApiResponse::sendResponse(new PostResource($updatedpost), 'Post updated successfully');

        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to update post');
        }
    }

    public function destroy($id)
    {
        $this->authorizeAccess('enable_delete');
        Cache::flush();
        try {
            $result = $this->posts->delete($id);

        if (!$result['success']) {

            $status = $result['message'] === 'Post not found.' ? 404: 400;

            return response()->json(['success' => false, 'message' => $result['message']], $status);
        }

        return response()->json(['success' => true, 'message' => $result['message']], 200);
        } catch (\Exception $e) {
               
            return ApiResponse::sendResponseFailed([], 'Failed to delete post');
        }
    }

}