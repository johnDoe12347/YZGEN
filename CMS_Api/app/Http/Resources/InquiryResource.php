<?php

namespace App\Http\Resources;

use App\Http\Resources\BaseResource;

class InquiryResource extends BaseResource
{
    /**
     * Transform the resource into an array.
     */
    public function toArray($request)
    {
        return [
            'id'             => $this->id,
            'contact_name'   => $this->contact_name,
            'contact_email'  => $this->contact_email,
            'phone'          => $this->phone,
            'subject'        => $this->subject,
            'message'        => $this->message,
            'department_id'  => $this->department_id,
            'status'         => $this->status,
            'internal_notes' => $this->internal_notes,
            'ip_address'     => $this->ip_address,
        ] + $this->commonFields();
    }
}