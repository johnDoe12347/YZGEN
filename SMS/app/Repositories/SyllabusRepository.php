<?php

namespace App\Repositories;

use App\Models\Syllabus;
use Illuminate\Support\Facades\Storage;

class SyllabusRepository
{
    public function store($request)
    {
        $file = $request['file'];
        $ext = $file->getClientOriginalExtension();
        $fileName = uniqid() . "." . $ext;
        $file->move(public_path() . "/upload/syllabus/", $fileName);
        try {
            Syllabus::create([
                'syllabus_name'           => $request['syllabus_name'],
                'syllabus_file_path'      => "public/upload/syllabus/" . $fileName,
                'class_id'                => $request['class_id'],
                'course_id'               => $request['course_id'],
                'session_id'              => $request['session_id']
            ]);
        } catch (\Exception $e) {
            throw new \Exception('သင်ရိုးညွန်းဆိုင်ရာများ ဖန်တီးရန် မအောင်မြင်ပါ' . $e->getMessage());
        }
    }

    public function getByClass($class_id)
    {
        return Syllabus::where('class_id', $class_id)->get();
    }

    public function getByCourse($course_id)
    {
        return Syllabus::where('course_id', $course_id)->get();
    }
    public function update($id, array $data)
    {
        $syllabus = Syllabus::findOrFail($id);

        // Handle file update (optional)
        if (isset($data['file'])) {
            // delete old file if needed
            // Storage::delete($syllabus->file_path);

            $path = $data['file']->store('syllabus');
            $data['file_path'] = $path;
        }

        $syllabus->update($data);

        return $syllabus;
    }
}
