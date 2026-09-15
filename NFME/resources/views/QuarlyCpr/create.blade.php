@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col">
                <div class="row pt-2">
                    <div class="col ps-4">
                        <p class="display-6 mb-2 fw-bold" style="font-size: 24px">
                            @lang('localizationkeys.QuarterlyCprGrade')
                        </p>
                        <div class="mb-2 mt-2 bg-white-10 p-4" style="border-radius: 10px">
                            <form method="GET" action="{{ route('quarly-cpr.create') }}" class="row mb-3 align-items-end">
                                <div class="col-md-3">
                                    <label for="class_id">@lang('localizationkeys.SelectClass')</label>
                                    <select name="class_id" class="form-select" onchange="this.form.submit()">
                                        <option value="">@lang('localizationkeys.SelectClass')</option>
                                        @foreach($school_classes as $class)
                                            <option value="{{ $class->id }}" {{ $class_id == $class->id ? 'selected' : '' }}>
                                                {{ $class->class_name }}
                                            </option>
                                        @endforeach
                                    </select>
                                </div>

                                @if(!empty($class_id))
                                    <div class="col-md-3">
                                        <label for="student_id">@lang('localizationkeys.SelectStudent')</label>
                                        <select name="student_id" class="form-select" onchange="this.form.submit()">
                                            <option value="">@lang('localizationkeys.AllStudents')</option>
                                            @foreach($students_dropdown as $student)
                                                <option value="{{ $student->student->id }}" {{ request('student_id') == $student->student->id ? 'selected' : '' }}>
                                                    {{ $student->student->first_name }}
                                                </option>
                                            @endforeach
                                        </select>
                                    </div>
                                @endif

                                <div class="col-md-3">
                                    <a href="{{ route('quarly-cpr.index') }}" class="btn btn-outline-primary">
                                        <i class="fa-solid fa-list-ul"></i> @lang('localizationkeys.ViewList')
                                    </a>
                                </div>
                            </form>

                            @if($students_table)
                                <form action="{{ route('quarly-cpr.store') }}" method="POST">
                                    @csrf
                                    <input type="hidden" name="class_id" value="{{ $class_id }}">

                                    <table class="table table-bordered">
                                        <thead>
                                            <tr>
                                                <th>#</th>
                                                <th>@lang('localizationkeys.Students')</th>
                                                <th>@lang('localizationkeys.Subjects')</th>
                                                @foreach ($chapter_end_types as $chapter_end_type)
                                                    <th>{{ $chapter_end_type->chapter_end_name }}</th>
                                                @endforeach
                                                <th>@lang('localizationkeys.AverageGrade')</th>
                                                <th>@lang('localizationkeys.Note')</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            @php $Sindex = 1; @endphp
                                            @foreach($students_table as $student)
                                                @foreach($courses as $course)
                                                    <tr>
                                                        <td>{{ $Sindex++ }}</td>
                                                        <td>{{ $student->student->first_name }}</td>
                                                        <td>{{ $course->course_name }}</td>

                                                        @foreach($chapter_end_types as $chapter_end_type)
                                                            @php
                                                                $existing = $students_with_cprs[$student->student->id][$course->id][$chapter_end_type->id] ?? null;
                                                            @endphp
                                                            <td>
                                                                <select class="form-select"
                                                                    name="student_cpr[{{ $student->student->id }}][{{ $course->id }}][{{ $chapter_end_type->id }}][grade]">
                                                                    <option value="">-</option>
                                                                    @foreach(['A', 'B', 'C', 'D'] as $grade)
                                                                        <option value="{{ $grade }}" {{ ($existing['grade'] ?? '') == $grade ? 'selected' : '' }}>
                                                                            @if($existing)
                                                                                {{ $existing['mark'] }}/{{ $existing['grade'] }}
                                                                            @else
                                                                                {{ $grade }}
                                                                            @endif
                                                                        </option>
                                                                    @endforeach
                                                                </select>
                                                                {{-- Hidden input for mark --}}
                                                                <input type="hidden" 
                                                                    name="student_cpr[{{ $student->student->id }}][{{ $course->id }}][{{ $chapter_end_type->id }}][mark]" 
                                                                    value="{{ $existing['mark'] ?? '' }}">
                                                            </td>   

                                                        @endforeach
                                                            <td>
                                                                <select class="form-select"
                                                                    name="student_cpr[{{ $student->student->id }}][{{ $course->id }}][overall_average_grade]">
                                                                    <option value="">-</option>
                                                                    @foreach(['A', 'B', 'C', 'D'] as $grade)
                                                                        <option value="{{ $grade }}" 
                                                                            {{ ($students_with_cprs[$student->student->id][$course->id]['averageGrade']['grade'] ?? '') == $grade ? 'selected' : '' }}>
                                                                            {{ $grade }}
                                                                        </option>
                                                                    @endforeach
                                                                </select>
                                                            </td>

                                                        {{-- Notes input --}}
                                                        <td>
                                                            <input type="text" class="form-control"
                                                                name="notes[{{ $student->student->id }}][{{ $course->id }}]"
                                                                value="{{ $existing['notes'] ?? '' }}">
                                                        </td>
                                                    </tr>
                                                @endforeach
                                            @endforeach
                                        </tbody>
                                    </table>
                                    {{ $students_table->appends(request()->query())->links() }}

                                    <button type="submit" class="btn btn-primary">
                                        <i class="fa-solid fa-check pe-2"></i>@lang('localizationkeys.Save')
                                    </button>
                                </form>
                            @endif
                        </div>
                    </div>
                </div>
                @include('layouts.footer')
            </div>
        </div>
    </div>
@endsection