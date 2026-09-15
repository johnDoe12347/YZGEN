<?php

namespace App\Repositories;
use App\Interfaces\IFaqRepository;
use App\Models\FaqModel;

class FaqRepository implements IFaqRepository
{
    public function getAll()
    {
        return FaqModel::where('is_delete',0)->get();
    }

    public function getById($id)
    {
        return FaqModel::where('is_delete',0)->find($id);
    }

    public function dropdownFaq()
    {
        return FaqModel::where('is_delete', 0)
            ->get()
            ->map(function ($item) {
                return [
                    'id' => $item->id,
                    'question' => $item->question['en'] ?? null,
                    'answer' => $item->answer['en'] ?? null,
                ];
            });
    }

    public function create(array $data)
    {
        return FaqModel::create($data)->fresh();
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
        return FaqModel::where('is_delete', 0)->get();
    }
}