<?php

namespace App\Repositories;
use App\Models\DocumentModel;
use App\Interfaces\IDocumentRepository;

class DocumentRepository implements IDocumentRepository
{
    public function getAll($departmentId = null, $categoryId = null)
    {
        $document=DocumentModel::where('is_delete',0);
        if($departmentId){
            $document->where('department_id',$departmentId);
        }
        if($categoryId){
            $document->where('category_id',$categoryId);
        }
        return $document->latest()->get();
    }

    public function getById($id)
    {
        return  DocumentModel::where('id', $id)->where('is_delete', 0)->first();
    }

    public function create(array $data)
    {
        return DocumentModel::create($data)->fresh();
    }

    public function update($id, array $data)
    {
        $document = DocumentModel::where('id', $id)->where('is_delete', 0)->first();

        if (!$document) {
            return null;
        }
        $document->update($data);
        return $document;
    }

    public function delete($id)
    {
        $document= DocumentModel::where('id', $id)->where('is_delete', 0)->first();
        if(!$document){
            return false;
        }
        $document->is_delete =1;
        $document->deleted_at =now();
        $document->save();
        return true;
    }

    public function getByLng($lng)
    {
        return DocumentModel::where('is_delete', 0)->where('status', 'published')->get();
    }
}