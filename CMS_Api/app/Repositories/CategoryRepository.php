<?php

namespace App\Repositories;
use App\Interfaces\ICategoryRepository;
use App\Models\CategoryModel;

class CategoryRepository implements ICategoryRepository
{
    public function getAll()
    {
        return CategoryModel::where('is_delete', 0)->orderBy('sort_order','asc')->get();
    }

    public function getById($id)
    {
        return CategoryModel::where('is_delete', 0)->find($id);
    }

    public function dropdownCategory()
    {
        return CategoryModel::where('is_delete',0)->select('id','name_en')->get();
    }

    public function getByLang($lng)
    {
        $category=CategoryModel::where('is_delete', 0)->orderBy('sort_order','asc')->get();
        return $category;
    }

    public function create(array $data)
    {
       $category= CategoryModel::create($data);
       return $category->fresh();
    }

    public function update($id,array $data)
    {
        $category = CategoryModel::where('is_delete', 0)->find($id);
        if(!$category) {
            return null;
        }
        $category->update($data);
        return $category;
    }

    public function delete($id)
    {
        $category = CategoryModel::where('id', $id)
            ->where('is_delete', 0)
            ->first();

        if (!$category) {
            return [
                'success' => false,
                'message' => 'Category not found.'
            ];
        }

        if ($category->posts()->where('is_delete', 0)->exists()) {
            return [
                'success' => false,
                'message' => 'Cannot delete this Category because it is used in Posts.'
            ];
        }

        if ($category->tags()->where('is_delete', 0)->exists()) {
            return [
                'success' => false,
                'message' => 'Cannot delete this Category because it is used in Tags.'
            ];
        }

        if ($category->documents()->where('is_delete', 0)->exists()) {
            return [
                'success' => false,
                'message' => 'Cannot delete this Category because it is used in Documents.'
            ];
        }

        if ($category->formSchemas()->where('is_delete', 0)->exists()) {
            return [
                'success' => false,
                'message' => 'Cannot delete this Category because it is used in Form Schemas.'
            ];
        }

        if ($category->jobCareers()->where('is_delete', 0)->exists()) {
            return [
                'success' => false,
                'message' => 'Cannot delete this Category because it is used in Job Careers.'
            ];
        }

        if ($category->pages()->where('is_delete', 0)->exists()) {
            return [
                'success' => false,
                'message' => 'Cannot delete this Category because it is used in Pages.'
            ];
        }
        if ($category->faqs()->where('is_delete', 0)->exists()) {
            return [
                'success' => false,
                'message' => 'Cannot delete this Category because it is used in FAQs.'
            ];
        }

        if ($category->bods()->where('is_delete', 0)->exists()) {
            return [
                'success' => false,
                'message' => 'Cannot delete this Category because it is used in BODs.'
            ];
        }

        if ($category->loanCalculatorRules()->where('is_delete', 0)->exists()) {
            return [
                'success' => false,
                'message' => 'Cannot delete this Category because it is used in Loan Calculator Rules.'
            ];
        }

        CategoryModel::where(function ($q) use ($category) {
                $q->where('slug', $category->slug)
                ->where('sort_order', $category->sort_order);
            })
            ->where('is_delete', 1)
            ->forceDelete();

        
        $category->is_delete = 1;
        $category->deleted_at = now();
        $category->save();

        return [
            'success' => true,
            'message' => 'Category deleted successfully.'
        ];
    }

    public function getParentChild()
    {
        return CategoryModel::where('is_delete', 0)
            ->with(['child' => function ($query) {
                $query->where('is_delete', 0)
                    ->orderBy('sort_order', 'asc');
            }])
            ->orderBy('id', 'asc')
            ->get();
    }

    public function getParentChildByLng($lng)
    {
        return CategoryModel::where('is_delete', 0) 
            ->with(['child' => function ($query) use ($lng) {
                $query->where('is_delete', 0)
                    ->orderBy('sort_order', 'asc');
            }])
            ->orderBy('sort_order', 'asc')
            ->get();
    }

}