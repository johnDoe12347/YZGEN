<?php

namespace App\Http\Controllers;

use App\Responses\ApiResponse;
use App\Interfaces\ICommentRepository;
use App\Http\Resources\CommentResource;
use App\Http\Requests\CommentCreateRequest;
use App\Http\Requests\CommentUpdateRequest;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\Cache;

class CommentController extends RBACController
{
    protected ICommentRepository $comment;

    public function __construct(ICommentRepository $comment)
    {
        $this->comment = $comment;
    }
    
    public function index()
    {
        try {
                $postId = request()->query('post_id');
                $userId = request()->query('user_id');
                $comments = $this->comment->getAll($postId, $userId);
            return ApiResponse::sendResponse(CommentResource::collection($comments)->resolve(),'Comments retrieved successfully' );

        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([],'Failed to retrieve comments');
        }
    }
    
    public function show($id)
    {
        try {
            $comment = $this->comment->getById($id);
            if (!$comment) {
                return ApiResponse::sendResponseFailed([],'Comment not found',404);
            }
            return ApiResponse::sendResponse(new CommentResource($comment),'Comment retrieved successfully');

        } catch (\Exception $e) {

            return ApiResponse::sendResponseFailed([],'Failed to retrieve comment');
        }
    }

    public function store(CommentCreateRequest $request)
    {
        try {
            $data = $request->validated();
            $comment = $this->comment->create($data);
            return ApiResponse::sendResponse(new CommentResource($comment),'Comment created successfully' );

        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([],'Failed to create comment');
        }
    }

    public function update(CommentUpdateRequest $request, $id)
    {
        $this->authorizeAccess('enable_update');
        Cache::flush();
        try {
            $comment = $this->comment->update($id,$request->validated());

            if (!$comment) {
                return ApiResponse::sendResponseFailed([],'Comment not found', 404);
            }
            return ApiResponse::sendResponse(new CommentResource($comment),'Comment updated successfully');

        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to update comment' );
        }
    }

    public function destroy($id)
    {
        $this->authorizeAccess('enable_delete');
        Cache::flush();
        try {
            $comment = $this->comment->delete($id);
            if (!$comment) {
                return ApiResponse::sendResponseFailed([],'Comment not found', 404 );
            }
            return ApiResponse::sendResponse([], 'Comment deleted successfully' );

        } catch (\Exception $e) {

            return ApiResponse::sendResponseFailed([],'Failed to delete comment');
        }
    }
}