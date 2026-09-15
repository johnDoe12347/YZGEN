<?php

namespace App\Http\Resources;
use App\Http\Resources\BaseResource;

class TagResource extends BaseResource
{
    /**
     * Transform the resource into an array.
     *
     * @param  \Illuminate\Http\Request  $request
     * @return array
     */
    public function toArray($request)
    {
        return [
            'tag' =>$this->tag,
            'post_id' => $this->post_id,
            'category_id' => $this->category_id,
        ] + $this->commonFields();
    }
}