<?php

namespace App\Repositories;
use App\Interfaces\IDepartmentRepository;
use App\Models\DepartmentModel;

class DepartmentRepository implements IDepartmentRepository
{
    public function getAll()
    {
        return DepartmentModel::where('is_delete', 0)->get();
    }

    //for backOffice dropdown bind process
    public function dropdownDepartment()
    {
        $departments = DepartmentModel::where('is_delete', 0)->get();
            return $departments->map(function ($department) {
                return [
                    'id' => $department->id,
                    'name_en' => $department->name_en
                ];
            });
    }

    public function getById($id)
    {
        return DepartmentModel::where('id', $id)->where('is_delete', 0)->first();
    }

    public function create(array $data)
    {
        $department = DepartmentModel::create($data);
        return $department->fresh();
    }

    public function update($id, array $data)
    {
        $department = DepartmentModel::where('id', $id)->where('is_delete', 0)->first();
        if ($department) {
            $department->update($data);
            return $department;
        }
        return null;
    }

    public function delete($id)
    {
        $department = DepartmentModel::where('id', $id)
            ->where('is_delete', 0)
            ->first();

        if (!$department) {
            return [
                'success' => false,
                'message' => 'Department not found.'
            ];
        }

        if ($department->users()->where('is_delete', 0)->exists()) {
            return [
                'success' => false,
                'message' => 'Cannot delete because it is used in Users.'
            ];
        }

        if ($department->posts()->where('is_delete', 0)->exists()) {
            return [
                'success' => false,
                'message' => 'Cannot delete because it is used in Posts.'
            ];
        }

        if ($department->inquiries()->where('is_delete', 0)->exists()) {
            return [
                'success' => false,
                'message' => 'Cannot delete because it is used in Inquiries.'
            ];
        }

        if ($department->jobCareers()->where('is_delete', 0)->exists()) {
            return [
                'success' => false,
                'message' => 'Cannot delete because it is used in Job Careers.'
            ];
        }

        if ($department->branches()->where('is_delete', 0)->exists()) {
            return [
                'success' => false,
                'message' => 'Cannot delete because it is used in Branches.'
            ];
        }

        if ($department->documents()->where('is_delete', 0)->exists()) {
            return [
                'success' => false,
                'message' => 'Cannot delete because it is used in Documents.'
            ];
        }

        DepartmentModel::where('is_delete', 1)
            ->where(function ($query) use ($department) {

                $query->where('name_en', $department->name_en)
                    ->orWhere('name_my', $department->name_my)
                    ->orWhere('code', $department->code);
            })
            ->forceDelete();

        $department->is_delete = 1;
        $department->deleted_at = now();
        $department->save();

        return [
            'success' => true,
            'message' => 'Department deleted successfully.'
        ];
    }

    //api simple endpoint : https://tst-cms-api.samuraigiant.com/api/v1/department?lng=en 
    public function getDepartmentByLng($lng)
    {
        $departments = DepartmentModel::where('is_delete', 0)->where('is_public_contact', 1)->get();
        return $departments->map(function ($department) use ($lng) {
            return [
                'id' => $department->id,
                'name' => match ($lng) {
                    'my' => $department->name_my ?? $department->name_en,
                    'ch' => $department->name_ch ?? $department->name_en,
                    default => $department->name_en,
                },
                'support_email' => $department->email, // for email integrtion with public contact form 
                'support_hotline' => $department->extension_phone // support hotline for public contact form
            ];
        });
    }
}
