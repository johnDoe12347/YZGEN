<?php

namespace App\Repositories;
use App\Interfaces\IFormSubmissionAttachmentRepository;
use App\Models\FormSubmissionAttachmentModel;

class FormSubmissionAttachmentRepository implements IFormSubmissionAttachmentRepository
{
    public function getAll($pageId = null)
    {
        $query = FormSubmissionAttachmentModel::where('is_delete', 0)->with('formSubmission');

        if (!is_null($pageId)) {
            $query->where('page_id', $pageId); // Replace 'page_id' with your actual database column name
        }

        return $query->get();
    }
    public function getById($id)
    {
        return FormSubmissionAttachmentModel::where('id', $id)->where('is_delete', 0)->first();
    }

    public function create(array $data)
    {
        return FormSubmissionAttachmentModel::create($data)->fresh();
    }

    public function update($id, array $data)
    {
        $attachment = $this->getById($id);

        if (!$attachment) {
            return null;
        }

        $attachment->update($data);

        return $attachment->fresh();
    }

    public function delete($id)
    {
        $attachment = $this->getById($id);
        if($attachment){
            $attachment->is_delete = 1;
            $attachment->deleted_at = now();
            $attachment->save();
            return true;
        }
        return false;
    }
}