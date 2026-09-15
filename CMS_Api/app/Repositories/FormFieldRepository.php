<?php

namespace App\Repositories;
use App\Interfaces\IFormFieldRepository;
use App\Models\FormFieldModel;

class FormFieldRepository implements IFormFieldRepository
{
    public function getAll($pageId =null)
    {
        $getall =FormFieldModel::where('is_delete', 0);
        if($pageId !==null){
            $getall->where('page_id',$pageId);
        }
        return $getall->orderBy('sort_order', 'asc')->get();
    }

    public function getById($id)
    {
        return FormFieldModel::where('id', $id)
            ->where('is_delete', 0)
            ->first();
    }

    public function create(array $data)
    {
        return FormFieldModel::create($data)->fresh();
    }

    public function update($id, array $data)
    {
        $field = FormFieldModel::where('id', $id)->first();

        if (!$field) {
            return null;
        }

        $field->update($data);

        return $field->fresh();
    }

    public function delete($id)
    {
        $field=FormFieldModel::where('id',$id)->where('is_delete',0)->first();
        if($field){
            $field->is_delete = 1;
            $field->deleted_at = now();
            $field->save();
            return true;
        }
        return false;
    }

    public function getByLng($lng){
        return FormFieldModel::with('formschema')->where('is_delete', 0)->orderBy('sort_order', 'asc')->get();
    }

    public function getFormFieldByFormSchemaId($formSchemaId)
    {
        return FormFieldModel::with(['formSchema.page', 'formSchema.category'])
            ->where('form_schema_id', $formSchemaId)
            ->where('is_delete', 0)
            ->orderBy('sort_order', 'asc') 
            ->get();
    }
}