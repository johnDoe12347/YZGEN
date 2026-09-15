<?php

namespace App\Http\Resources;
use App\Http\Resources\BaseResource;

class CommentResource extends BaseResource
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
            'post_id' => $this->post_id,
            'user_id' => $this->user_id,
            'guest_name' =>$this->guest_name,
            'guest_email' =>$this->guest_email,
            'content' =>$this->content,
            'status' =>$this->status,
        ]+ $this->commonFields();
    }
}