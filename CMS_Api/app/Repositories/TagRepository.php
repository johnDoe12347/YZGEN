<?php

namespace App\Repositories;
use App\Models\TagModel;
use App\Interfaces\ITagRepository;

class TagRepository implements ITagRepository
{
    public function searchByTag($keyword)
    {

        return TagModel::where('is_delete', 0)
            ->where('tag', 'LIKE', '%' . $keyword . '%')
            ->with(['post', 'category'])
            ->get();
    }

    public function store(array $data)
    {
         TagModel::create([
                'tag' => $data['tag'],
                'post_id' => $data['post_id'],
                'category_id' => $data['category_id'],
            ]);
    }

    public function getByPostId($post_id)
    {
        $tag = TagModel::where('post_id', $post_id)->first();
        return $tag;
    }

    public function update($id, array $data)
    {
        $tagUpdate = TagModel::where('id',$id)->first();
        $data['updated_at'] =now();
        $tagUpdate->update($data);
    }

    public function deleteByPostId($post_id)
    {
        $tags = TagModel::where('post_id', $post_id)->get();
                foreach ($tags as $tag) {
                    $tag['is_delete'] = 1;
                    $tag['deleted_at'] = now();
                    $tag->save();
                }
    }

}