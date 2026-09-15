<?php

namespace App\Repositories;

use App\Interfaces\SemesterInterface;
use App\Models\Course;
use App\Models\SchoolClass;
use App\Models\Semester;
use App\Models\SchoolSession;
use App\Models\Section;
use App\Models\Syllabus;

class SemesterRepository implements SemesterInterface
{
    public function create(array $request)
    {
        try {
            $current_session_id = SchoolSession::latest()->value('id');

            Semester::where('session_id', $current_session_id)->delete();

            Semester::create([
                'semester_name' => $request['semester_name'],
                'start_date'    => $request['start_date'],
                'end_date'      => $request['end_date'],
                'session_id'    => $current_session_id,
            ]);
        } catch (\Exception $e) {
            throw new \Exception('Failed to create School Semester. ' . $e->getMessage());
        }
    }

    public function getAll($session_id)
    {
        return Semester::where('session_id', $session_id)->orderBy('id', 'desc')->get();
    }
    public function copySchoolClassBySession($second_latest_session_id)
    {
        try {
            $current_session_id = SchoolSession::latest()->first()->id;
            // delete school classes of current session if any
            SchoolClass::where('session_id', $current_session_id)->delete();
            $previous_shcoolClass = SchoolClass::where('session_id', $second_latest_session_id)->get();
            foreach ($previous_shcoolClass as $class) {
                $new_class = $class->replicate();
                $new_class->session_id = $current_session_id;
                $new_class->save();
            }
        } catch (\Exception $e) {
            throw new \Exception('Failed to copy School Classes. ' . $e->getMessage());
        }
    }

    public function copySectionBySession($second_latest_session_id)
    {
        try {
            $current_session_id = SchoolSession::latest()->first()->id;
            // delete school classes of current session if any
            Section::where('session_id', $current_session_id)->delete();
            $previous_sections = Section::where('session_id', $second_latest_session_id)->get();
            foreach ($previous_sections as $section) {
                $new_section = $section->replicate();
                $new_section->session_id = $current_session_id;
                $new_section->class_id = SchoolClass::where('session_id', $current_session_id)->where('class_name', $section->schoolClass->class_name)->first()->id;
                $new_section->save();
            }
        } catch (\Exception $e) {
            throw new \Exception('Failed to copy Section. ' . $e->getMessage());
        }
    }

    public function copyCourseBySession($second_latest_session_id)
    {
        try {
            $current_session_id = SchoolSession::latest()->first()->id;
            // delete school classes of current session if any
            Course::where('session_id', $current_session_id)->delete();
            $previous_courses = Course::where('session_id', $second_latest_session_id)->get();
            foreach ($previous_courses as $course) {
                $new_course = $course->replicate();
                $new_course->session_id = $current_session_id;
                $new_course->class_id = SchoolClass::where('session_id', $current_session_id)->where('class_name', $course->schoolClass->class_name)->first()->id;
                $new_course->save();
            }
        } catch (\Exception $e) {
            throw new \Exception('Failed to copy courses. ' . $e->getMessage());
        }
    }

    public function copySyllabusBySession($second_latest_session_id)
    {
        try {
            $current_session_id = SchoolSession::latest()->first()->id;
            // delete syllabus of current session if any
            Syllabus::where('session_id', $current_session_id)->delete();
            $previous_syllabus = Syllabus::where('session_id', $second_latest_session_id)->get();
            foreach ($previous_syllabus as $syllabus) {
                $new_syllabus = $syllabus->replicate();
                $new_syllabus->session_id = $current_session_id;
                $new_syllabus->class_id = SchoolClass::where('session_id', $current_session_id)->where('class_name', $syllabus->schoolClass->class_name)->first()->id;
                $new_syllabus->course_id = Course::where('session_id', $current_session_id)->where('course_name', $syllabus->course->course_name)->first()->id;
                $new_syllabus->save();
            }
        } catch (\Exception $e) {
            throw new \Exception('Failed to copy syllabus. ' . $e->getMessage());
        }
    }

    public function findBySessionId($sessionId)
    {
        return Semester::where('session_id', $sessionId)->first();
    }
}
