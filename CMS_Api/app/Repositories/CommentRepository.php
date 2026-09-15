<?php

namespace App\Repositories;
use App\Interfaces\ICommentRepository;
use App\Models\CommentModel;

class CommentRepository implements ICommentRepository
{
    public function getAll($postId = null, $userId = null)
    {
        $cmd = CommentModel::where('is_delete', 0);

        if ($postId) {
            $cmd->where('post_id', $postId);
        }

        if ($userId) {
            $cmd->where('user_id', $userId);
        }

        return $cmd->latest()->get();
    }
    
    public function getById($id)
    {
        return CommentModel::where('is_delete', 0)->find($id);
    }

    public function create(array $data)
    {
        return CommentModel::create($data)->fresh();
    }

    public function update($id, array $data)
    {
        $comment = CommentModel::where('is_delete', 0)->find($id);
        if (!$comment) {
            return null;
        }
        $data['updated_at'] =now();
        $comment->update($data);
        return $comment;
    }

   public function delete($id)
    {
        $comment = CommentModel::where('is_delete', 0)->find($id);

        if (!$comment) {
            return false;
        }

        $comment->is_delete = 1;
        $comment->deleted_at = now();
        $comment->save();

        return true;
    }
}