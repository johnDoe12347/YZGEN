@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')

            <div class="col mt-3">
                <p class="fw-bold fs-4">@lang('localizationkeys.EditDaily5C')</p>

                @if(session('success'))
                    <div class="alert alert-success">{{ session('success') }}</div>
                @endif

                @if(session('error'))
                    <div class="alert alert-danger">{{ session('error') }}</div>
                @endif
                <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                    <form action="{{ route('daily-cpr.update', $dailyCpr->id) }}" method="POST">
                        @csrf
                        @method('PUT')

                        <div class="row mb-3">
                            <div class="col-md-4">
                                <label class="form-label">@lang('localizationkeys.StudentName'):</label>
                                <input type="text" class="form-control"
                                    value="{{ optional($dailyCpr->student)->first_name ?? 'Unknown' }}" disabled>
                            </div>

                            <div class="col-md-4">
                                <label class="form-label">@lang('localizationkeys.Class'):</label>
                                <input type="text" class="form-control"
                                    value="{{ optional($dailyCpr->class)->class_name ?? 'N/A' }}" disabled>
                            </div>

                            <div class="col-md-4">
                                <label class="form-label">@lang('localizationkeys.RecordedDate'):</label>
                                <input type="date" class="form-control"
                                    value="{{ \Carbon\Carbon::parse($dailyCpr->recorded_at)->format('Y-m-d') }}" disabled>
                            </div>
                        </div>

                        <div class="row mb-3">
                            <div class="col-md-4">
                                <label for="personal_type_id"
                                    class="form-label">@lang('localizationkeys.PersonalType')</label>
                                <select name="assessment_criteria_id" id="assessment_criteria_id"
                                    class="form-select @error('assessment_criteria_id') is-invalid @enderror" required>
                                    @foreach($assessmentCriteria as $type)
                                        <option value="{{ $type->id }}" {{ $dailyCpr->assessment_criteria_id == $type->id ? 'selected' : '' }}>
                                            {{ $type->criteria_name }}
                                        </option>
                                    @endforeach
                                </select>
                                @error('personal_type_id')
                                    <div class="invalid-feedback">{{ $message }}</div>
                                @enderror
                            </div>

                            <div class="col-md-4">
                                <label for="grade" class="form-label">@lang('localizationkeys.Grade')</label>
                                <select name="grade" id="status" class="form-select @error('grade') is-invalid @enderror"
                                    required>
                                    <option value="A" {{ $dailyCpr->grade === 'A' ? 'selected' : '' }}>A</option>
                                    <option value="B" {{ $dailyCpr->grade === 'B' ? 'selected' : '' }}>B</option>
                                    <option value="C" {{ $dailyCpr->grade === 'C' ? 'selected' : '' }}>C</option>
                                    <option value="D" {{ $dailyCpr->grade === 'D' ? 'selected' : '' }}>D</option>
                                </select>
                                @error('grade')
                                    <div class="invalid-feedback">{{ $message }}</div>
                                @enderror
                            </div>
                            <div class="col-md-4">
                                <label for="notes" class="form-label">@lang('localizationkeys.Note')</label>
                                <textarea type="text" name="notes" id="notes"
                                    class="form-control @error('notes') is-invalid @enderror"
                                    value="{{ old('notes', $dailyCpr->notes) }}"></textarea>
                                @error('notes')
                                    <div class="invalid-feedback">{{ $message }}</div>
                                @enderror
                            </div>
                        </div>
                        <div class="d-flex gap-2">
                            <button type="submit" class="btn btn-outline-primary">
                                @lang('localizationkeys.Update')</button>
                            <a href="{{ route('daily-cpr.index') }}"
                                class="btn btn-outline-danger">
                                @lang('localizationkeys.Cancel')</a>
                        </div>
                    </form>
                </div>
            </div>
        </div>
    </div>
@endsection