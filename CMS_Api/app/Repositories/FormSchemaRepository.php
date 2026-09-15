<?php

namespace App\Repositories;
use App\Interfaces\IFormSchemaRepository;
use App\Models\FormSchemaModel;

class FormSchemaRepository implements IFormSchemaRepository
{
    public function getAll($pageId =null)
    {
        $getall =FormSchemaModel::where('is_delete', 0);
        if($pageId !==null){
            $getall->where('page_id',$pageId);
        }
        return $getall->get();
    }

    public function dropdownFormSchema()
    {
        return FormSchemaModel::where('is_delete',0)->select('id','form_title')->get();
    }

    public function getById($id)
    {
        return FormSchemaModel::where('id',$id)->where('is_delete',0)->first();
    }

    public function create(array $data)
    {
        return FormSchemaModel::create($data)->fresh();
    }

    public function update($id, array $data)
    {
        $formSchema=FormSchemaModel::where('id',$id)->where('is_delete',0)->first();
        if($formSchema){
            $formSchema->update($data);
            return $formSchema;
        }
        return null;
    }

    public function delete($id)
    {
        $formSchema=FormSchemaModel::where('id',$id)->where('is_delete',0)->first();
        if (!$formSchema) {
            return [
                'success' => false,
                'message' => 'Form Schema not found.'
            ];
        }

        if ($formSchema->formSubmission()->where('is_delete', 0)->exists()) {
            return [
                'success' => false,
                'message' => 'Cannot delete this Form Schema because it is referenced by Form Submission.'
            ];
        }
        if ($formSchema->fields()->where('is_delete', 0)->exists()) {
            return [
                'success' => false,
                'message' => 'Cannot delete this Form Schema because it is referenced by Form Field.'
            ];
        }

        FormSchemaModel::where('is_delete', 1)
            ->where(function ($query) use ($formSchema) {
                $query->where('product_type', $formSchema->product_type);
            })
            ->forceDelete();
    
            $formSchema->is_delete = 1;
            $formSchema->deleted_at = now();
            $formSchema->save();
            
        return [
            'success' => true,
            'message' => 'Form Schema deleted successfully.'
        ];
        
    }

    public function getByLng($lng){
        return FormSchemaModel::with('page','category')->where('is_delete', 0)->get();
    }
    
}