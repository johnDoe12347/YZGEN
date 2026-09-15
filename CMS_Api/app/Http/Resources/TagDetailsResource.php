<?php

namespace App\Http\Resources;
use App\Http\Resources\BaseResource;
class TagDetailsResource extends BaseResource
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
            'id' => $this->id,
            'tag' => $this->tag,
            'post' => new PostResource($this->whenLoaded('post')),
            'category' => new CategoryResource($this->whenLoaded('category'))
        ] + $this->commonFields();
    }
}