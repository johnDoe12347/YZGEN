<?php

namespace App\Repositories;

use App\Models\MessageBox;
use App\Interfaces\MessageBoxInterface;
use App\Models\Promotion;
use App\Models\AssignedTeacher;
use Carbon\Carbon;

class MessageBoxRepository implements MessageBoxInterface
{
   public function getAll($perPage = 10, $user = null, $request = null)
{
    $query = MessageBox::with([
        'sender',
        'receiver',
        'schoolClass',
        'session'
    ])->where('is_delete', 0);

    // ROLE FILTER
    if ($user) {

        if ($user->role == 'Student') {
            $query->where('sender_id', $user->id);
        }

        elseif ($user->role == 'Teacher') {

            $query->where(function ($q) use ($user) {

                $q->where('receiver_id', $user->id)
                  ->orWhere('receiver_type', 'General')
                  ->orWhere(function ($sub) use ($user) {
                      $sub->where('receiver_type', 'LeaveRequest')
                          ->where('receiver_id', $user->id);
                  });
            });
        }

        elseif (
            $user->role == 'Admin' || optional($user->roleDetail)->is_system_admin
        ) {
            // full access
        }
        else {
            $query->whereRaw('1 = 0');
        }
    }

    if ($request && $request->sent_date) {

        try {
            $date = \Carbon\Carbon::createFromFormat('d/m/Y', $request->sent_date)
                ->format('Y-m-d');
        } catch (\Exception $e) {
            $date = $request->sent_date;
        }

        $query->whereDate('created_at', $date);
    }

    if ($request && $request->receiver_type) {
        $query->where('receiver_type', $request->receiver_type);
    }

    if ($request && $request->student_name) {

        $name = $request->student_name;

        $query->whereHas('sender', function ($q) use ($name) {
            $q->where('first_name', 'like', "%$name%")
              ->orWhere('last_name', 'like', "%$name%");
        });
    }

    return $query->latest()->paginate($perPage);
}

    public function getById($id)
    {
        return MessageBox::with([
            'sender',
            'receiver',
            'schoolClass',
            'session'
        ])->where('is_delete', 0)->findOrFail($id);
    }

    public function create(array $data)
    {
        $user = auth()->user();

        $promotion = Promotion::where('student_id', $user->id)
            ->latest()
            ->first();

        if (!$promotion) {
            throw new \Exception("Student promotion not found");
        }

        $receiverType = $data['receiver_type'];
        $receiverId = $data['receiver_id'] ?? null;

        if ($receiverType == 'General' || $receiverType == 'SchoolFeesPayment') {
            $receiverId = null;
        }

        if ($receiverType == 'LeaveRequest') {

            $assignedTeacher = AssignedTeacher::where('class_id', $promotion->class_id)
                ->where('session_id', $promotion->session_id)
                ->where('is_main_on_class_subject', 1)
                ->first();

            if (!$assignedTeacher) {
                throw new \Exception("Assigned class teacher not found");
            }

            $receiverId = $assignedTeacher->teacher_id;
        }

        if (!empty($data['requested_date'])) {
            try {
                $data['requested_date'] = Carbon::createFromFormat(
                    'd/m/Y',
                    $data['requested_date']
                )->format('Y-m-d');
            } catch (\Exception $e) {
                // already Y-m-d or invalid
            }
        }

        return MessageBox::create([
            'sender_id' => $user->id,
            'sender_type' => $user->role == 'Student' ? 'Student' : 'Parent',
            'receiver_id' => $receiverId,
            'receiver_type' => $receiverType,
            'subject' => $data['subject'] ?? null,
            'message' => $data['message'] ?? '',
            'comments' => $data['comments'] ?? null,
            'school_fees_payment_img_url' => $data['school_fees_payment_img_url'] ?? null,
            'requested_date' => $data['requested_date'] ?? null,
            'requested_status' => $data['requested_status'] ?? 'FullDay',
            'class_id' => $promotion->class_id,
            'session_id' => $promotion->session_id,
            'status' => 'Open',
            'updated_at' => null,
        ]);
    }

    public function update($id, array $data)
    {
        $model = MessageBox::findOrFail($id);

        if (!empty($data['requested_date'])) {
            try {
                $data['requested_date'] = Carbon::createFromFormat(
                    'd/m/Y',
                    $data['requested_date']
                )->format('Y-m-d');
            } catch (\Exception $e) {}
        }

        $model->update([
            'subject' => $data['subject'] ?? $model->subject,
            'message' => $data['message'] ?? $model->message,
            'receiver_id' => $data['receiver_id'] ?? $model->receiver_id,
            'receiver_type' => $data['receiver_type'] ?? $model->receiver_type,
            'requested_date' => $data['requested_date'] ?? $model->requested_date,
            'requested_status' => $data['requested_status'] ?? $model->requested_status,
            'comments' => $data['comments'] ?? $model->comments,
        ]);

        return $model;
    }

    public function delete($id)
    {
        return MessageBox::findOrFail($id)->update([
            'is_delete' => 1
        ]);
    }

    public function markAsSeen($id)
    {
        return MessageBox::where('id', $id)
            ->where('is_delete', 0)
            ->update([
                'status' => 'Seen',
                'updated_at' => now(),
            ]);
    }
}