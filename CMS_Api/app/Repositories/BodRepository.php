<?php

namespace App\Repositories;
use App\Interfaces\IBodRepository;
use App\Models\BodModel;

class BodRepository implements IBodRepository
{
    public function getAll()
    {
        return BodModel::where('is_delete',0)->get();
    }

    public function getById($id)
    {
        return BodModel::where('is_delete',0)->find($id);
    }

    public function create(array $data)
    {
        return BodModel::create($data)->fresh();
    }

    public function update($id,array $data)
    {
        $faq = $this->getById($id);

        if ($faq) {
            $faq->update($data);
            return $faq;
        }

        return null;
    }
    
    public function delete($id)
    {
        $faq = $this->getById($id);
        if ($faq) {
            $faq->is_delete = true;
            $faq->deleted_at = now();
            $faq->save();
        }
        return false;
    }

    public function getByLng($lng)
    {
        return BodModel::where('is_delete', 0)->get();
    }
}