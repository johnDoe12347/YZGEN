@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')

            <div class="col mt-3">
                <p class="fw-bold fs-4">@lang('localizationkeys.EditAttendance')</p>

                @if(session('success'))
                    <div class="alert alert-success">{{ session('success') }}</div>
                @endif

                @if(session('error'))
                    <div class="alert alert-danger">{{ session('error') }}</div>
                @endif
                <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                    <form action="{{ route('studentAttendance.update', $attendance->id) }}" method="POST">
                        @csrf
                        @method('PUT')

                        <div class="row mb-3">
                            <div class="col-md-4">
                                <label class="form-label">@lang('localizationkeys.StudentName'):</label>
                                <input type="text" class="form-control"
                                    value="{{ optional($attendance->student)->first_name ?? 'Unknown' }}" disabled>
                            </div>

                            <div class="col-md-4">
                                <label class="form-label">@lang('localizationkeys.Class'):</label>
                                <input type="text" class="form-control"
                                    value="{{ optional($attendance->class)->class_name ?? 'N/A' }}" disabled>
                            </div>

                            <div class="col-md-4">
                                <label class="form-label">@lang('localizationkeys.AttendanceDate'):</label>
                                <input type="text" class="form-control"
                                    value="{{ $attendance->attendanced_date ? \Carbon\Carbon::parse($attendance->attendanced_date)->format('d-m-Y') : '' }}"
                                    disabled>
                            </div>
                        </div>

                        <div class="row mb-3">
                            <div class="col-md-4">
                                <label for="status" class="form-label">@lang('localizationkeys.Status')</label>
                                <select name="status" id="status" class="form-select @error('status') is-invalid @enderror"
                                    required>
                                    <option value="present" {{ $attendance->status === 'present' ? 'selected' : '' }}>
                                        @lang('localizationkeys.Present')
                                    </option>
                                    <option value="halfdayabsent" {{ $attendance->status === 'halfdayabsent' ? 'selected' : '' }}>@lang('localizationkeys.HalfDayAbsent')
                                    </option>
                                    <option value="fulldayabsent" {{ $attendance->status === 'fulldayabsent' ? 'selected' : '' }}>@lang('localizationkeys.FullDayAbsent')
                                    </option>
                                    <option value="other" {{ $attendance->status === 'other' ? 'selected' : '' }}>
                                        @lang('localizationkeys.Other')
                                    </option>
                                </select>
                                @error('status')
                                    <div class="invalid-feedback">{{ $message }}</div>
                                @enderror
                            </div>

                            <div class="col-md-8">
                                <label for="remarks" class="form-label">@lang('localizationkeys.Remarks')</label>
                                <input type="text" name="remarks" id="remarks"
                                    class="form-control @error('remarks') is-invalid @enderror"
                                    value="{{ old('remarks', $attendance->remarks) }}">
                                @error('remarks')
                                    <div class="invalid-feedback">{{ $message }}</div>
                                @enderror
                            </div>
                        </div>

                        <div class="d-flex gap-2">
                            <button type="submit" class="btn btn-outline-primary">@lang('localizationkeys.Update')
                            </button>
                            <a href="{{ route('studentAttendance.index') }}" class="btn btn-outline-danger">
                                @lang('localizationkeys.Cancel')</a>
                        </div>
                    </form>
                </div>
            </div>
        </div>
    </div>
@endsection