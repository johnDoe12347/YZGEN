<?php

namespace App\Interfaces;

interface SemesterInterface
{
    public function create(array $request);

    public function getAll($session_id);
    public function copySchoolClassBySession($second_latest_session_id);
    public function copySectionBySession($second_latest_session_id);
    public function copyCourseBySession($second_latest_session_id);
    public function copySyllabusBySession($second_latest_session_id);
    public function findBySessionId($session_id);
}
