@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                <p class="fw-bold my-3 ms-4" style="font-size:20px">
                    @lang('localizationkeys.EditSyllabus')
                </p>

                @include('session-messages')

                <div class="col-lg-5 ps-4">
                    <div class="p-3 border bg-white-10 shadow-sm">

                        <form action="{{ route('syllabus.update', $syllabus->id) }}" method="POST"
                            enctype="multipart/form-data">
                            @csrf
                            @method('PUT')

                            <input type="hidden" name="session_id" value="{{ $current_school_session_id }}">

                            {{-- Class --}}
                            <div class="mb-3">
                                <label>@lang('localizationkeys.SyllabusHeader')</label>
                                <select class="form-select" name="class_id" required id="inputAssignToClass">
                                    @foreach ($school_classes as $school_class)
                                        <option value="{{ $school_class->id }}" {{ $school_class->id == $syllabus->class_id ? 'selected' : '' }}>
                                            {{ $school_class->class_name }}
                                        </option>
                                    @endforeach
                                </select>
                            </div>

                            {{-- Course --}}
                            <div class="mb-3">
                                <label>@lang('localizationkeys.SelectSubject')</label>
                                <select class="form-select" name="course_id" id="course-select">
                                    <option value="{{ $syllabus->course_id }}" selected>
                                        {{ $syllabus->course->course_name ?? 'Current Course' }}
                                    </option>
                                </select>
                            </div>

                            {{-- Name --}}
                            <div class="mb-3">
                                <label>@lang('localizationkeys.SyllabusName')</label>
                                <input type="text" class="form-control" name="syllabus_name"
                                    value="{{ $syllabus->syllabus_name }}" required>
                            </div>

                            {{-- File (optional on edit) --}}
                            <div class="mb-3">
                                <label>@lang('localizationkeys.SyllabusFile')</label>
                                <input type="file" class="form-control" name="file">
                                <small class="text-muted">
                                    Leave empty to keep existing file
                                </small>
                            </div>

                            <button type="submit" class="btn-outline-primary  btn ">
                                @lang('localizationkeys.Update')
                            </button>
                            <a href="{{ route('class.list') }}">
                                    <button type="button" class=" px-3 btn btn-outline-danger">
                                     @lang('localizationkeys.Cancel')
                                    </button>
                                </a>

                        </form>

                    </div>
                </div>
            </div>
        </div>
    </div>
@endsection