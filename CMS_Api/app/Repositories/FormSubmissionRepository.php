<?php

namespace App\Repositories;
use App\Interfaces\IFormSchemaRepository;
use App\Interfaces\IFormSubmissionRepository;
use App\Interfaces\IFormSubmissionStatusLogRepository;
use App\Models\FormSubmissionModel;
use Illuminate\Support\Facades\Auth;
use Illuminate\Support\Facades\DB;

class FormSubmissionRepository implements IFormSubmissionRepository
{
    protected IFormSchemaRepository $repo;
    protected IFormSubmissionStatusLogRepository $logRepo; 

    public function __construct(IFormSchemaRepository $repo,IFormSubmissionStatusLogRepository $logRepo)
    {
        $this->repo = $repo;
        $this->logRepo =$logRepo;
    }
    public function getAll($formSchemaId = null)
    {
        return FormSubmissionModel::query()
            ->where('is_delete', 0)
            ->when($formSchemaId, function ($query, $formSchemaId) {
                $query->where('form_schema_id', $formSchemaId);
            })
            ->orderByDesc('id')
            ->get();
    }

    public function getById($id)
    {
        return FormSubmissionModel::where('id', $id)
            ->where('is_delete', 0)
            ->first();
    }

    public function create(array $data)
    {
        return DB::transaction(function () use ($data) {
            $data['ip_address'] = request()->ip();
            $prefix = $this->getPrefix($data['form_schema_id']);

            $lastSubmission = FormSubmissionModel::lockForUpdate()
                ->where('reference_no', 'like', $prefix . '-' . date('Y') . '-%')
                ->latest('id')
                ->first();

            $nextNumber = 1;

            if ($lastSubmission) {
                $parts = explode('-', $lastSubmission->reference_no);

                if (isset($parts[2])) {
                    $nextNumber = (int) $parts[2] + 1;
                }
            }

            $data['reference_no'] = sprintf('%s-%s-%06d',$prefix,date('Y'),$nextNumber);

            $data['submitted_at'] = now();

            $data['user_id'] = Auth::id();

            return FormSubmissionModel::create($data)->fresh();
        });
    }

    public function update($id, array $data)
    {
        $submission = FormSubmissionModel::where('id', $id)
            ->where('is_delete', 0)
            ->first();

        if (!$submission) {
            return null;
        }

        $oldStatus = $submission->status;

        $submission->update($data);

        if (isset($data['status']) && $data['status'] !== $oldStatus) {

            $this->logRepo->create([
                'form_submission_id' => $submission->id,
                'from_status' => $oldStatus,
                'to_status' => $data['status'],
                'internal_note' => $data['internal_note'], 
                'changed_by' =>Auth::id(),
                'changed_at' => now(),
                'created_by' => Auth::id(),
            ]);
        }

        return $submission;
    }

    public function delete($id)
    {
        $submission = FormSubmissionModel::where('id', $id)
            ->where('is_delete', 0)
            ->first();

        if (!$submission) {
            return [
                'success' => false,
                'message' => 'Form Submission not found.'
            ];
        }

        if ($submission->formSubmissionAttachment()->where('is_delete', 0)->exists()) {
            return [
                'success' => false,
                'message' => 'Cannot delete this Form Submission because it is referenced by Form Submission Attachment.'
            ];
        }

        $oldStatus = $submission->status;

        $note = 'Submission deleted by admin';

        $submission->is_delete = 1;
        $submission->deleted_at = now();
        $submission->save();

        $this->logRepo->create([
            'form_submission_id' => $submission->id,
            'from_status' => $oldStatus,
            'to_status' => 'deleted',
            'internal_note' => $note,
            'changed_by' => Auth::id(),
            'changed_at' => now()
        ]);

        return [
            'success' => true,
            'message' => 'Form Submission deleted successfully.'
        ];
    }

    /**
     * Generate prefix from form schema product type.
     *
     * car-loan    => CL
     * home-loan   => HL
     * credit-card => CC
     */
    private function getPrefix($formSchemaId): string
    {
        $schema = $this->repo->getById($formSchemaId);

        if (!$schema || empty($schema->product_type)) {
            return 'FM';
        }

        return collect(explode('-', $schema->product_type))
            ->map(fn ($word) => strtoupper(substr($word, 0, 1)))
            ->implode(''); // implode() means join array elements into a single string.
    }
}