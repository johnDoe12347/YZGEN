<?php

namespace App\Repositories;
use App\Models\PostModel;
use App\Interfaces\IPostRepository;
use App\Interfaces\ITagRepository;
use Illuminate\Support\Facades\Auth;

class PostRepository implements IPostRepository
{
    protected $tagRepo;

    public function __construct(ITagRepository $tagRepo)
    {
        $this->tagRepo = $tagRepo;
    }

    public function all()
    {
        return PostModel::where('is_delete', 0)->orderBy('sort_order', 'asc')->get();
    }

    public function dropdownPost()
    {
        return PostModel::where('is_delete',0)->select('id','title_en')->get();
    }

    public function find($id)
    {
        return PostModel::where('is_delete', 0)->where('id', $id)->first();
    }

    public function create(array $data)
    {
        if (!empty($data['is_public'])) {
            $data['published_at'] = now();
        }
        $data['author_id'] = Auth::id();
        $post = PostModel::create($data);

        if (!empty($data['tag'])) {
            $this->tagstore($data['tag'], $post->id, $post->category_id);
        }
        return $post->fresh();
    }

    public function update($id, array $data)
    {
        $post = PostModel::where('is_delete', 0)->where('id', $id)->first();

        if (!$post) {
            return null;
        }

        $post->update($data);


        if (isset($data['tag'])) {
            $tag = $this->tagRepo->getByPostId($id);

            if ($tag) {
                $this->tagRepo->update($tag->id, [
                    'tag' => $post->tag,
                    'category_id' => $post->category_id
                ]);
            } else {
                $this->tagstore($data['tag'], $post->id, $post->category_id);
            }
        }

        return $post->fresh();
    }

    public function tagstore($tag, $post_id, $category_id)
    {
        $this->tagRepo->store([
            'tag' => $tag,
            'post_id' => $post_id,
            'category_id' => $category_id,
        ]);
    }

    public function delete($id)
    {
        $post = PostModel::where('id', $id)->where('is_delete', 0)->first();

        if (!$post) {
            return [
                'success' => false,
                'message' => 'Post not found.'
            ];
        }

        PostModel::where(function ($q) use ($post) {
                $q->where('sort_order', $post->sort_order);
            })
            ->where('is_delete', 1)
            ->forceDelete();

        $post->is_delete = 1;
        $post->deleted_at = now();
        $post->save();

        if (!empty($post->tag)) {
            $this->tagRepo->deleteByPostId($post->id);
        }

        if ($post->comment()->exists()){
           $post->comment()->update([
                'is_delete' => 1,
                'deleted_at' => now(),
                'updated_by' => Auth::id()
            ]);
        }

        return [
            'success' => true,
            'message' => 'Post deleted successfully.'
        ];
    }

    public function getByLng($lng)
    {
        return PostModel::where('is_delete', 0)->where('status', 'published')->orderBy('created_at', 'desc')->get();
    }

    public function findDetailById($id)
    {
        return PostModel::where('is_delete', 0)->where('status', 'published')->where('id', $id)->first();
    }
}