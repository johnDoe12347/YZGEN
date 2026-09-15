<?php

namespace App\Repositories;
use App\Models\InquiryModel;
use App\Interfaces\IInquiryRepository;

class InquiryRepository implements IInquiryRepository
{
    public function getAll($departmentId = null, $status = null, $subject = null)
    {
        $inquiry = InquiryModel::where('is_delete', 0);

        if ($departmentId) {
            $inquiry->where('department_id', $departmentId);
        }

        if ($status) {
            $inquiry->where('status', $status);
        }

        if ($subject) {
            $inquiry->where('subject', 'LIKE', "%{$subject}%");
        }

        return $inquiry->latest()->get();
    }

    public function getById($id)
    {
        return InquiryModel::where('is_delete', 0)
            ->findOrFail($id);
    }

    public function create(array $data)
    {
        return InquiryModel::create($data)->fresh();
    }

    public function update($id, array $data)
    {
        $inquiry = InquiryModel::where('is_delete', 0)->findOrFail($id);

        $inquiry->update($data);

        return $inquiry;
    }

    public function delete($id)
    {
        $inquiry = InquiryModel::find($id);

        if (!$inquiry) {
            return false;
        }

        $inquiry->is_delete=1;
        $inquiry->deleted_at=now();
        $inquiry->save();

        return true;
    }
}