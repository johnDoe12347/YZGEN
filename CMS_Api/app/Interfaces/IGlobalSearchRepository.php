<?php

namespace App\Interfaces;

interface IGlobalSearchRepository
{
    public function search(string $keyword, ?string $lng = null, ?string $type = null);
}
